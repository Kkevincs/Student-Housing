// "2 times a week", "Every 2 weeks" ... from the chore's timesPerWeek / everyWeeks
function howOftenText(chore) {
    if (chore.everyWeeks > 1) {
        return `Every ${chore.everyWeeks} weeks`;
    }
    if (chore.timesPerWeek >= 7) {
        return "Every day";
    }
    if (chore.timesPerWeek === 1) {
        return "Every week";
    }
    return `${chore.timesPerWeek} times a week`;
}

// "2026-12-08T00:00:00" -> "2026-12-08" (the API sends dates without a time zone)
function dayKey(date) {
    return date.substring(0, 10);
}

function dayKeyOf(date) {
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${date.getFullYear()}-${month}-${day}`;
}

function shortDate(key) {
    return new Date(key + "T00:00:00").toLocaleDateString(undefined, { weekday: "short", day: "numeric", month: "short" });
}

// One colour per housemate: calendar__event, --2, --3, --4 (then it starts over)
function colourOf(students, studentId) {
    const index = students.findIndex(s => s.id === studentId);
    return index % 4;
}

function showCalendar(schedule, housemates) {
    const calendar = document.getElementById("calendar");
    let html = `<div class="calendar__head"></div>`;
    for (const day of ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"]) {
        html += `<div class="calendar__head">${day}</div>`;
    }

    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const last = new Date(today);
    last.setDate(last.getDate() + 29);

    // start on the Monday of this week, end on the Sunday of the last planned week
    const date = new Date(today);
    date.setDate(date.getDate() - ((date.getDay() + 6) % 7));

    while (date <= last) {
        html += `<div class="calendar__week">${date.toLocaleDateString(undefined, { day: "numeric", month: "short" })}</div>`;
        for (let i = 0; i < 7; i++) {
            const key = dayKeyOf(date);
            const inPeriod = date >= today && date <= last;
            let events = "";
            for (const item of schedule.filter(s => dayKey(s.date) === key)) {
                const colour = colourOf(housemates, item.studentId);
                const colourClass = colour === 0 ? "" : ` calendar__event--${colour + 1}`;
                const doneClass = item.done ? " calendar__event--done" : item.waitingForCheck ? " calendar__event--waiting" : "";
                const state = item.done ? " (done)" : item.waitingForCheck ? " (waiting for check)" : "";
                events += `<span class="calendar__event${colourClass}${doneClass}" title="${item.studentName}${state}">${item.choreName}</span>`;
            }
            html += `<div class="calendar__cell${inPeriod ? "" : " calendar__cell--off"}"><div class="calendar__date">${date.getDate()}</div>${events}</div>`;
            date.setDate(date.getDate() + 1);
        }
    }
    calendar.innerHTML = html;

    document.getElementById("calendar-legend").innerHTML = housemates
        .map((s, index) => `<span><i class="${index % 4 === 0 ? "" : "c" + (index % 4 + 1)}"></i>${s.name}</span>`)
        .join("");
}

function showMyTodo(schedule, me) {
    const list = document.getElementById("my-todo-list");
    const today = dayKeyOf(new Date());
    const week = new Date();
    week.setDate(week.getDate() + 7);
    const weekKey = dayKeyOf(week);

    const mine = schedule.filter(s => s.studentId === me.id && !s.done && dayKey(s.date) >= today && dayKey(s.date) < weekKey);
    if (mine.length === 0) {
        list.innerHTML = `<li class="list__item"><div class="list__main"><div class="list__title">Nothing this week</div></div></li>`;
        return;
    }
    list.innerHTML = mine.map(s => `
        <li class="list__item">
            <div class="list__main">
                <div class="list__title">${s.choreName}</div>
                <div class="list__meta">${shortDate(dayKey(s.date))}</div>
            </div>
            ${s.waitingForCheck
                ? `<span class="list__meta">Waiting for check</span>`
                : `<button class="btn btn--sm" type="button" data-id="${s.assignmentId}">Done</button>`}
        </li>`).join("");
}

// Housemates' chores that wait for a check (not my own: I can't check those)
function showToCheck(schedule, me) {
    const toCheck = schedule.filter(s => s.waitingForCheck && s.studentId !== me.id);
    document.getElementById("to-check-card").hidden = toCheck.length === 0;
    document.getElementById("to-check-list").innerHTML = toCheck.map(s => `
        <li class="list__item">
            <div class="list__main">
                <div class="list__title">${s.choreName}</div>
                <div class="list__meta">${s.studentName}, ${shortDate(dayKey(s.date))}</div>
            </div>
            <div class="actions">
                <button class="btn btn--sm" type="button" data-reject="${s.assignmentId}">Reject</button>
                <button class="btn btn--sm btn--primary" type="button" data-approve="${s.assignmentId}">Approve</button>
            </div>
        </li>`).join("");
}

function showChoreTable(chores, schedule) {
    const table = document.getElementById("chore-table");
    table.innerHTML = "";
    const today = dayKeyOf(new Date());

    for (const chore of chores) {
        const planned = schedule.filter(s => s.choreId === chore.id);
        const next = planned.find(s => !s.done && dayKey(s.date) >= today);
        const nextText = next ? `${shortDate(dayKey(next.date))}, ${next.studentName}` : "-";
        const done = planned.filter(s => s.done).length;

        table.innerHTML += `
            <tr>
                <td><a class="row-link" href="edit_chore.html?id=${chore.id}">${chore.name}</a></td>
                <td>${howOftenText(chore)}</td>
                <td>${nextText}</td>
                <td>${done} of ${planned.length}</td>
            </tr>`;
    }
    if (chores.length === 0) {
        table.innerHTML = `<tr><td colspan="4" class="empty">No chores yet. Add one!</td></tr>`;
    }
}

let schedule = [];

async function showChores() {
    const me = await GetMe();
    const chores = await GetAllChore();
    schedule = await GetSchedule();

    // the housemates in the schedule, in a fixed order so their colour stays the same
    const housemates = [];
    for (const item of schedule) {
        if (!housemates.some(h => h.id === item.studentId)) {
            housemates.push({ id: item.studentId, name: item.studentName });
        }
    }
    housemates.sort((a, b) => a.id - b.id);

    showCalendar(schedule, housemates);
    showMyTodo(schedule, me);
    showToCheck(schedule, me);
    showChoreTable(chores, schedule);
}

// Done: the chore now waits for a housemate to check it
document.getElementById("my-todo-list").addEventListener("click", async (event) => {
    const button = event.target.closest("button[data-id]");
    if (!button) {
        return;
    }
    button.disabled = true;
    const error = await MarkAssignmentDone(Number(button.dataset.id));
    if (error) {
        alert(error);
    }
    showChores();
});

document.getElementById("to-check-list").addEventListener("click", async (event) => {
    const approve = event.target.closest("button[data-approve]");
    const reject = event.target.closest("button[data-reject]");
    if (!approve && !reject) {
        return;
    }
    event.target.disabled = true;
    const error = approve
        ? await ApproveAssignment(Number(approve.dataset.approve))
        : await RejectAssignment(Number(reject.dataset.reject));
    if (error) {
        alert(error);
    }
    showChores();
});

document.getElementById("replan").addEventListener("click", async (event) => {
    const status = document.getElementById("replan-status");
    event.target.disabled = true;
    status.textContent = "Scheduling…";
    status.hidden = false;

    const result = await Replan();
    status.textContent = result && result.scheduled
        ? "The chores are planned for the next 30 days."
        : "Planning failed, try again later.";
    event.target.disabled = false;
    showChores();
});

showChores();
