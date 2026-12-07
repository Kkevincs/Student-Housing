let allLights = [];

function showLightState(light) {
    const bri = light.dimming ? Math.round(light.dimming.brightness / 100 * 254) : 254;
    HueWheel.set({ lightId: light.id, on: light.on.on, bri: bri });
}

async function showLightOptions() {
    const lights = await GetAllLights();

    allLights = lights;

    const params = new URLSearchParams(location.search);
    const id = params.get("id");
    
    const list = document.getElementById("hue-light");
    list.innerHTML = "";

    if(lights.length !== 0){
        for (const light of lights) { 
            list.innerHTML += ` 
                <option value="${light.id}">${light.metadata.name}</option>`;
        }

        const selectedId = id ? id : lights[0].id;
        const selectedLight = lights.find(l => l.id === selectedId) || lights[0];
        list.value = selectedLight.id; 
        showLightState(selectedLight);        
    }
    else{
        list.innerHTML += ` 
                <option value="">No lights found</option>`;
    }     
}

showLightOptions();

document.getElementById("hue-light").addEventListener("change", (event) => {
    const chosenId = event.target.value;
    const chosenLight = allLights.find(l => l.id === chosenId);
    if (chosenLight) {
        showLightState(chosenLight);
    }
});

document.addEventListener("hue-change", async (event) => {
    const detail = event.detail;

    if(!detail.lightId){
        return; 
    }

    const color = {
        on: detail.on,
        brightness: detail.bri,
        colorX: detail.xy[0],
        colorY: detail.xy[1],
        colorTemperature: detail.ct   
    };

    const result = await SetLightColor(detail.lightId, color);
    if (result == false){
        alert("Could not change the color.");
    }
});