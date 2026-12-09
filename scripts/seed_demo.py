"""Makes the demo accounts for the demo buttons on the login page.

Creates one owner, one house and two students in that house, so one student
can validate the other one's chores. Every account gets a random password.
The accounts are printed and saved to scripts/demo-accounts.txt
(or to the file in the DEMO_ACCOUNTS_FILE env variable).

docker-compose runs this on every deploy (service demo-seed). When the demo
accounts already exist it changes nothing and prints the saved accounts again.

Usage:
    python scripts/seed_demo.py                                # local docker (http://localhost:8080)
    python scripts/seed_demo.py https://api.satoriservices.nl  # deployed app
"""
import json
import os
import secrets
import string
import sys
import time
import urllib.error
import urllib.request

# must match AuthenticationService.DemoEmails
OWNER_EMAIL = "demo.owner@example.com"
STUDENT_EMAILS = ["demo.student1@example.com", "demo.student2@example.com"]

base_url = (sys.argv[1] if len(sys.argv) > 1 else "http://localhost:8080").rstrip("/")
accounts_file = os.environ.get("DEMO_ACCOUNTS_FILE") or os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "demo-accounts.txt")


def call(method, path, body=None, token=None):
    request = urllib.request.Request(base_url + path, method=method)
    request.add_header("Content-Type", "application/json")
    if token:
        request.add_header("Authorization", "Bearer " + token)
    data = json.dumps(body).encode() if body is not None else None
    try:
        with urllib.request.urlopen(request, data) as response:
            text = response.read().decode()
    except urllib.error.HTTPError as error:
        sys.exit(f"{method} {path} failed: {error.code} {error.read().decode()}")
    try:
        return json.loads(text)
    except ValueError:
        return text


def new_password():
    letters = string.ascii_letters + string.digits
    return "".join(secrets.choice(letters) for _ in range(14))


# wait for the API, on a deploy it is still starting and migrating
for attempt in range(90):
    try:
        existing = call("GET", "/Authentication/demo")
        break
    except (urllib.error.URLError, ConnectionError):
        time.sleep(2)
else:
    sys.exit(f"The API at {base_url} did not answer.")

if any(existing.values()):
    print("The demo accounts already exist, nothing changed.")
    if os.path.exists(accounts_file):
        print(open(accounts_file).read())
    else:
        print("Delete them first (see the end of this file) to make new ones.")
    sys.exit(0)

# owner
owner_password = new_password()
owner_token = call("POST", "/Owner/register",
                   {"name": "Demo Owner", "email": OWNER_EMAIL, "password": owner_password})

# house with two rooms
house_id = call("POST", "/House/new", {
    "city": "Utrecht", "street": "Demostraat", "houseNumber": 1, "postCode": None,
    "totalSquareMeter": 80, "pricePerRoom": 500, "rooms": 2
}, owner_token)["id"]
rooms = sorted((r for r in call("GET", "/Room", token=owner_token) if r["houseId"] == house_id),
               key=lambda r: r["roomnumber"])

# two students, one per room; the owner gets a temporary password, which we replace
students = []
for number, (email, room) in enumerate(zip(STUDENT_EMAILS, rooms), start=1):
    call("POST", "/Student", {
        "firstName": "Demo", "lastName": f"Student {number}", "dateOfBirth": "2003-01-01",
        "nationality": "Dutch", "phoneNumber": "0600000000", "email": email,
        "startDate": "2026-01-01", "endDate": "2028-01-01", "roomId": room["id"]
    }, owner_token)
    student_token = call("POST", f"/Authentication/demo/student{number}")["token"]
    password = new_password()
    call("PUT", "/Student/password", {"password": password}, student_token)
    students.append((email, password))

lines = [f"Demo accounts on {base_url} (house id {house_id})",
         f"Owner:     {OWNER_EMAIL}  {owner_password}"]
lines += [f"Student {i}: {email}  {password}" for i, (email, password) in enumerate(students, start=1)]
text = "\n".join(lines)
print(text)

with open(accounts_file, "w") as file:
    file.write(text + "\n")
print("Saved to " + accounts_file)

# To start over: in phpMyAdmin delete the two demo students (Students table), the demo owner
# (Owners table) and the Demostraat house, then run this script again.
