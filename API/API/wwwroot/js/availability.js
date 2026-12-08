// Clicking a day goes to the next choice; "" = available (no row in the database)
const choices = ["", "Desired", "Undesired", "Unavailable"];
const labels = { "": "Available", "Desired": "Prefer", "Undesired": "Prefer not", "Unavailable": "Unavailable" };

// date "2026-12-08" -> choice
const days = {};

function dayKeyOf(date) {
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${date.getFullYear()}-${month}-${day}`;
}

function showGrid() {
    const grid = document.getElementById("avail-grid");
    let html = "";
    for (const name of ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"]) {
        html += `<div class="calendar__head">${name}</div>`;
    }

    const date = new Date();
    date.setHours(0, 0, 0, 0);
    // empty boxes before today so the days line up under Mon..Sun
    for (let i = 0; i < (date.getDay() + 6) % 7; i++) {
        html += `<div></div>`;
    }
    for (let i = 0; i < 30; i++) {
        const key = dayKeyOf(date);
        const choice = days[key] || "";
        const text = date.toLocaleDateString(undefined, { day: "numeric", month: "short" });
        html += `<button type="button" class="avail-day avail-day--${choice}" data-day="${key}">${text}<small>${labels[choice]}</small></button>`;
        date.setDate(date.getDate() + 1);
    }
    grid.innerHTML = html;
}

async function loadAvailability() {
    const saved = await GetMyAvailability();
    for (const day of saved) {
        days[day.date.substring(0, 10)] = day.type;
    }
    showGrid();
}

document.getElementById("avail-grid").addEventListener("click", (event) => {
    const button = event.target.closest("button[data-day]");
    if (!button) {
        return;
    }
    const current = days[button.dataset.day] || "";
    days[button.dataset.day] = choices[(choices.indexOf(current) + 1) % choices.length];
    document.getElementById("avail-done").hidden = true;
    showGrid();
});

document.getElementById("avail-save").addEventListener("click", async (event) => {
    const error = document.getElementById("avail-error");
    const done = document.getElementById("avail-done");
    error.hidden = true;
    done.hidden = true;
    event.target.disabled = true;
    event.target.textContent = "Saving…";

    const list = Object.keys(days)
        .filter(key => days[key] !== "")
        .map(key => ({ date: key, type: days[key] }));
    const result = await SaveMyAvailability(list);

    event.target.disabled = false;
    event.target.textContent = "Save";
    if (!result) {
        error.hidden = false;
        return;
    }
    done.textContent = result.scheduled
        ? "Saved. The chores are planned around your availability."
        : "Saved, but the chores could not be re-planned right now.";
    done.hidden = false;
});

loadAvailability();
