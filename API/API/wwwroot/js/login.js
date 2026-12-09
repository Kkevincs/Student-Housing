const form = document.getElementById("login-form");

form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const email = document.getElementById("user").value;
    const password = document.getElementById("password").value;

    const result = await Login(email, password);
    goToStart(result);
});

// demo buttons, only shown when the demo login is set in the .env
GetDemoLogins().then(demo => {
    document.getElementById("demo-student").hidden = !demo.student;
    document.getElementById("demo-owner").hidden = !demo.owner;
    document.getElementById("demo-logins").hidden = !demo.student && !demo.owner;
});

document.getElementById("demo-student").addEventListener("click", async () => {
    goToStart(await DemoLogin("student"));
});

document.getElementById("demo-owner").addEventListener("click", async () => {
    goToStart(await DemoLogin("owner"));
});

function goToStart(result) {
    if (!result) {
        document.getElementById("login-error").hidden = false;
        return;
    }

    localStorage.setItem("token", result.token);
    localStorage.setItem("role", result.role);

    if (result.role === "Owner") {
        location.href = "admin.html";
    }
    else if (result.mustChangePassword) {
        // first login with the emailed temporary password
        localStorage.setItem("mustChangePassword", "true");
        location.href = "new_password.html";
    }
    else {
        localStorage.removeItem("mustChangePassword");
        location.href = "my_space.html";
    }
}
