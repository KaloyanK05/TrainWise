document.addEventListener("DOMContentLoaded", function () {
    const container = document.getElementById('scheduleTable');

    const initialData = exercisesFromServer.map(ex => [ex.name, "", "", ""]);

    const hot = new Handsontable(container, {
        data: initialData,
        colHeaders: ["Exercise", "Set 1", "Set 2", "Set 3"],
        rowHeaders: true,
        width: '100%',
        licenseKey: 'non-commercial-and-evaluation',
    });

    document.getElementById("saveBtn").addEventListener("click", function () {
        const schedule = hot.getData();

        fetch("/Trainings/Create?handler=Save", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ schedule: schedule })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    alert("Training saved!");
                }
            });
    });
});
