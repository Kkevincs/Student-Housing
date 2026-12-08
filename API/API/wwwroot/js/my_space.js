// "2026-12-08T00:00:00" -> "2026-12-08" (the API sends dates without a time zone)
function dayKeyOf(date) {
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${date.getFullYear()}-${month}-${day}`;
}

let myTodo = [];

async function showMySpace() {
    const me = await GetMe();
    const assignments = await GetAllAssignment();
    const chores = await GetAllChore();

    document.getElementById("welcome-name").textContent = `, ${me.firstName}`;

    // my open chores of today and the coming 6 days, the soonest first
    const today = dayKeyOf(new Date());
    const week = new Date();
    week.setDate(week.getDate() + 7);
    const weekKey = dayKeyOf(week);
    myTodo = assignments
        .filter(a => a.studentId === me.id && !a.done && a.date.substring(0, 10) >= today && a.date.substring(0, 10) < weekKey)
        .sort((a, b) => a.date.localeCompare(b.date));

    const list = document.getElementById("todo-list");
    list.innerHTML = "";

    if (myTodo.length === 0) {
        list.innerHTML = `<li class="list__item"><div class="list__main"><div class="list__title">Nothing to do</div></div></li>`;
    }

    for (const assignment of myTodo) {
        const chore = chores.find(c => c.id === assignment.choreId);
        const day = new Date(assignment.date.substring(0, 10) + "T00:00:00")
            .toLocaleDateString(undefined, { weekday: "long", day: "numeric", month: "short" });

        list.innerHTML += `
            <li class="list__item">
                <div class="list__main">
                    <div class="list__title">${chore.name} <span class="pts">+${chore.point}</span></div>
                    <div class="list__meta">${day}</div>
                </div>
                ${assignment.waitingForCheck
                    ? `<span class="list__meta">Waiting for check</span>`
                    : `<button class="btn btn--sm" type="button" data-id="${assignment.id}">Done</button>`}
            </li>`;
    }

    // points earned with chores my housemates approved
    const points = await GetMyPoints();
    document.getElementById("points-value").textContent = `${points} pts`;
    HmTheme.setPoints(points);
}

const todoList = document.getElementById("todo-list");
todoList.addEventListener("click", async (event) => {
    const button = event.target.closest("button[data-id]");
    if (!button) {
        return;
    }

    // Done: a housemate has to check it before it counts (and before the points come in)
    button.disabled = true;
    const error = await MarkAssignmentDone(Number(button.dataset.id));
    if (error) {
        alert(error);
    }
    showMySpace();
});

showMySpace();

showLights("my-space-lights", "my-space-lights-card");
