// Sends the request with the logged-in user's token.
// If the token is missing or expired the API answers 401, then we go back to the login page.
async function apiFetch(url, options = {}) {
    options.headers = {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${localStorage.getItem("token")}`
    };
    const response = await fetch(url, options);
    if (response.status === 401) {
        localStorage.removeItem("token");
        location.href = "login.html";
    }
    return response;
}

// Authentication
async function Login(email, password) {
    const response = await fetch("/Authentication/login", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ email: email, password: password })
    })
    if (!response.ok) {
        return null;
    }
    return await response.json();
}

// which demo logins are set in the .env
async function GetDemoLogins() {
    const response = await fetch("/Authentication/demo");
    if (!response.ok) {
        return { student: false, owner: false };
    }
    return await response.json();
}

// role is "student" or "owner"
async function DemoLogin(role) {
    const response = await fetch("/Authentication/demo/" + role, { method: "POST" });
    if (!response.ok) {
        return null;
    }
    return await response.json();
}

async function RegisterOwner(name, email, password) {
    const response = await fetch("/Owner/register", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ name: name, email: email, password: password })
    })
    if (!response.ok) {
        return null;
    }
    return await response.text();
}

// Assignment
async function GetAllAssignment() {
    const response = await apiFetch("/Assignment");
    const data = await response.json();
    //console.log(data);
    return data;
}

async function GetByIdAssignment(id){
    const response = await apiFetch(`/Assignment/${id}`)
    const data = await response.json();
    //console.log(data);
    return data;
}

async function Create(Assignment) {
    const response = await apiFetch("/Assignment", {
        method: "POST",
        body: JSON.stringify(Assignment)
    })

    GetAll();
}

async function DeleteAssignment(id) {
    const response = await apiFetch(`/Assignment/${id}`, {
        method: "DELETE"
    })

    console.log("Assignment deleted successfully")
    GetAll()
}

async function UpdateAssignment(Assignment) {
    const response = await apiFetch(`/Assignment/${Assignment.id}`, {
        method: "PUT",
        body: JSON.stringify(Assignment)
    })
    return response.ok;
}

// Chore
async function GetAllChore() {
    const response = await apiFetch("/Chore");
    const data = await response.json();
    console.log(data);
    return data;
}

async function GetByIdChore(id) {
    const response = await apiFetch(`/Chore/${id}`)
    const data = await response.json();
    console.log(data);
    return data;
}

// Returns { scheduled: true/false } or null when saving failed
async function CreateChore(Chore) {
    const response = await apiFetch("/Chore", {
        method: "POST",
        body: JSON.stringify(Chore)
    })
    if (!response.ok) {
        return null;
    }
    return await response.json();
}

// Chore check: I did my chore -> a housemate approves (points) or rejects it.
// Each returns null when it worked, otherwise the reason it didn't.
async function MarkAssignmentDone(id) {
    const response = await apiFetch(`/Assignment/${id}/done`, { method: "PUT" });
    return response.ok ? null : await response.text();
}

async function ApproveAssignment(id) {
    const response = await apiFetch(`/Assignment/${id}/approve`, { method: "PUT" });
    return response.ok ? null : await response.text();
}

async function RejectAssignment(id) {
    const response = await apiFetch(`/Assignment/${id}/reject`, { method: "PUT" });
    return response.ok ? null : await response.text();
}

// My points, earned with approved chores
async function GetMyPoints() {
    const response = await apiFetch("/Score/me");
    const data = await response.json();
    return data.amount;
}

// Chore schedule: the planned chores of my house for the next 30 days
async function GetSchedule() {
    const response = await apiFetch("/Schedule");
    if (!response.ok) {
        return [];
    }
    return await response.json();
}

// Plans the chores again. Returns { scheduled: true/false } or null
async function Replan() {
    const response = await apiFetch("/Schedule", { method: "POST" });
    if (!response.ok) {
        return null;
    }
    return await response.json();
}

// Availability: [{ date, type }] with type "Unavailable", "Undesired" or "Desired"
async function GetMyAvailability() {
    const response = await apiFetch("/Availability/me");
    return await response.json();
}

// Returns { scheduled: true/false } or null when saving failed
async function SaveMyAvailability(days) {
    const response = await apiFetch("/Availability/me", {
        method: "PUT",
        body: JSON.stringify(days)
    })
    if (!response.ok) {
        return null;
    }
    return await response.json();
}

async function DeleteChore(id) {
    const response = await apiFetch(`/Chore/${id}`, {
        method: "DELETE"
    })
    return response.ok;
    //console.log("Chore deleted successfully");
}

async function UpdateChore(Chore) {
    const response = await apiFetch(`/Chore/${Chore.id}`, {
        method: "PUT",
        body: JSON.stringify(Chore)

    })
    return response.ok;
    //console.log("Update was successful");
}

//Smart devices
async function GetAllLights() {
    const response = await apiFetch("/Light");
    if(!response.ok)
        return []; 
    const result = await response.json();
    return result.data;
}

async function SwitchLight(id, status) {
    const response = await apiFetch(`/Light/${id}`, {
        method: "PUT",
        body: JSON.stringify(status)
    });

    return response.ok;
}

async function SetLightColor(id, color) {
    const response = await apiFetch(`/Light/${id}/color`, {
        method: "PUT",
        body: JSON.stringify(color)
    });

    return response.ok;
}

async function GetAllTemperatures() {
    const response = await apiFetch("/Temperature");
    if(!response.ok)
        return []; 
    const result = await response.json();
    return result;
}

async function GetHueAddress() {
    const response = await apiFetch("/HueAuth/connect");
    const result = await response.json();
    return result.url;
}

async function GetHueStatus() {
    const response = await apiFetch("/HueAuth/status");
    const result = await response.json();
    return result.connected;
}

//House
async function GetAllHouse() {
    const response = await apiFetch("/House");
    const data = await response.json();
    return data;
}

async function GetByIdHouse(id) {
    const response = await apiFetch(`/House/${id}`)
    const data = await response.json();
    console.log(data)
}

// Owner: creates the address, the house and its free rooms in one go. Returns { id } or null.
async function AddHouse(House) {
    const response = await apiFetch("/House/new", {
        method: "POST",
        body: JSON.stringify(House)
    })
    if (!response.ok) {
        return null;
    }
    return await response.json();
}

async function CreateHouse(House) {
    const response = await apiFetch("/House", {
        method: "POST",
        body: JSON.stringify(House)


    })

    GetAll();
}

async function DeleteHouse(id) {
    const response = await apiFetch(`/House/${id}`, {
        method: "DELETE"
    })

    console.log("House deleted successfully")
    GetAll()

}

async function UpdateHouse(House) {
    const response = await apiFetch(`/House/${House.id}`, {
        method: "PUT",
        body: JSON.stringify(House)

    })

    console.log("Update was successful")
    GetAll();

}

// Location
async function GetAllLocation() {
    const response = await apiFetch("/Location");
    const data = await response.json();
    return data;
}

async function GetByIdLocation(id) {
    const response = await apiFetch(`/Location/${id}`)
    const data = await response.json();
    console.log(data)
}

async function CreateLocation(Location) {
    const response = await apiFetch("/Location", {
        method: "POST",
        body: JSON.stringify(Location)

    })

    GetAll();
}

async function DeleteLocation(id) {
    const response = await apiFetch(`/Location/${id}`, {
        method: "DELETE"
    })

    console.log("Location deleted successfully")
    GetAll()

}

async function UpdateLocation(Location) {
    const response = await apiFetch(`/Location/${Location.id}`, {
        method: "PUT",
        body: JSON.stringify(Location)

    })

    console.log("Update was successful")
    GetAll();
}

// Room
async function GetAllRoom() {
    const response = await apiFetch("/Room");
    const data = await response.json();
    return data;
}

async function GetByIdRoom(id) {
    const response = await apiFetch(`/Room/${id}`)
    const data = await response.json();
    console.log(data)
}

async function CreateRoom(Room) {
    const response = await apiFetch("/Room", {
        method: "POST",
        body: JSON.stringify(Room)


    })

    GetAll();
}

async function DeleteRoom(id) {
    const response = await apiFetch(`/Room/${id}`, {
        method: "DELETE"
    })

    console.log("Room deleted successfully")
    GetAll()

}

async function UpdateRoom(Room) {
    const response = await apiFetch(`/Room/${Room.id}`, {
        method: "PUT",
        body: JSON.stringify(Room)

    })

    console.log("Update was successful")
    GetAll();
}

// Score
async function GetAllScore() {
    const response = await apiFetch("/Score");
    const data = await response.json();
    console.log(data);
}

async function GetByIdScore(id) {
    const response = await apiFetch(`/Score/${id}`)
    const data = await response.json();
    // console.log(data);
    return data;
}

async function CreateScore(Score) {
    const response = await apiFetch("/Score", {
        method: "POST",
        body: JSON.stringify(Score)
    })

    GetAll();
}

async function DeleteScore(id) {
    const response = await apiFetch(`/Score/${id}`, {
        method: "DELETE"
    })

    console.log("Score deleted successfully")
    GetAll()

}

async function UpdateScore(Score) {
    const response = await apiFetch(`/Score/${Score.id}`, {
        method: "PUT",
        body: JSON.stringify(Score)

    })

    console.log("Update was successful")
    GetAll();
}

// Student
async function GetAllStudent() {
    const response = await apiFetch("/Student");
    const data = await response.json();
    // console.log(data);
    return data;
}

async function GetOwnerMe() {
    const response = await apiFetch("/Owner/me");
    const data = await response.json();
    return data;
}

async function GetMe() {
    const response = await apiFetch("/Student/me");
    const data = await response.json();
    return data;
}

async function GetByIdStudent(id) {
    const response = await apiFetch(`/Student/${id}`)
    const data = await response.json();
    console.log(data)
}

async function CreateStudent(Student) {
    const response = await apiFetch("/Student", {
        method: "POST",
        body: JSON.stringify(Student)
    })
    if (!response.ok) {
        return null;
    }
    // { emailSent: true/false }
    return await response.json();
}

async function DeleteStudent(id) {
    const response = await apiFetch(`/Student/${id}`, {
        method: "DELETE"
    })
    return response.ok;
}

async function UpdateStudent(Student) {
    const response = await apiFetch(`/Student/${Student.id}`, {
        method: "PUT",
        body: JSON.stringify(Student)

    })

    console.log("Update was successful")
    GetAll();
}

async function ChangePassword(password) {
    const response = await apiFetch("/Student/password", {
        method: "PUT",
        body: JSON.stringify({ password: password })
    })
    return response.ok;
}
