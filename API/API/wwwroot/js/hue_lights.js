async function showLights(listId, cardId) {
    const lights = await GetAllLights();

    const list = document.getElementById(listId);
    list.innerHTML = "";   
    
    if(lights.length !== 0){
        const card = document.getElementById(cardId);
        card.hidden = false;

        for (const light of lights) {  
    
            list.innerHTML += `
                <li class="list__item">
                    <a href="light_color.html?id=${light.id}" class="row-link">${light.metadata.name}</a>
                    <span class="switch"><input type="checkbox" id="${light.id}" role="switch" ${light.on.on ? "checked" : ""} data-id="${light.id}"><span class="switch__track"></span></span>
                </li>`;
        }
    }
    
    list.addEventListener("change", async (event) => {
        const newStatus = event.target.checked;
        const id = event.target.dataset.id;

        const result = await SwitchLight(id, newStatus);
        if(result){
            return;
        }
        else{
            alert("Failed to switch light");
            event.target.checked = !newStatus;
        }
    });
}


