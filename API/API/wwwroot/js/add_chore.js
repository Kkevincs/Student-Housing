const form = document.getElementById("add-chore-form");

// "Created by" and "Creation date" show who is adding it, today
async function fillCreator() {
    const me = await GetMe();
    document.getElementById("chore-created-by").value = me.firstName;
    document.getElementById("chore-created-date").value = new Date().toLocaleDateString();
}
fillCreator();

form.addEventListener("submit", async (event) => {
    event.preventDefault();
    //console.log("submit works");
    const name = document.getElementById("chore-name").value;
    const description = document.getElementById("chore-description").value;
    // the option value is "times a week-every N weeks", e.g. "2-1" = twice a week
    const frequency = document.getElementById("chore-frequency").value.split("-");
    const point = Number(document.getElementById("chore-points").value);

    // the creator (studentId) and the house are set by the API from the login token
    const chore = {
        name: name,
        description: description,
        timesPerWeek: Number(frequency[0]),
        everyWeeks: Number(frequency[1]),
        point: point,
    }
    // console.log(chore);

    const button = form.querySelector('button[type="submit"]');
    button.disabled = true;
    button.textContent = "Scheduling…";

    const added = await CreateChore(chore);

    if(added){
        if(!added.scheduled){
            alert("The chore is saved, but it could not be scheduled yet. Use Re-plan on the Chores page later.");
        }
        location.href = "chore_submitted.html";
    }
    else{
        button.disabled = false;
        button.textContent = "Submit";
        alert("Chore creation failed, try again.");
    }
});
