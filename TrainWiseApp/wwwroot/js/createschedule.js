document.addEventListener('DOMContentLoaded', function () {

    // --- Use the correct IDs from your HTML ---
    const addExerciseBtn = document.getElementById('add-exercise-btn');
    const exerciseSelect = document.getElementById('exerciseSelection');
    const defaultSetsInput = document.getElementById('defaultSetsInput');
    const addedExercisesList = document.getElementById('added-exercises-list');

    // --- Safety check if elements don't exist ---
    if (!addExerciseBtn || !exerciseSelect || !defaultSetsInput || !addedExercisesList) {
        console.error("One or more required elements for create-schedule script not found.");
        return; // Stop script execution if elements are missing
    }

    // --- Add Exercise Button Listener ---
    addExerciseBtn.addEventListener('click', function () {
        const selectedOption = exerciseSelect.options[exerciseSelect.selectedIndex];
        const exerciseName = selectedOption.text;
        const exerciseId = selectedOption.value;
        const defaultSets = parseInt(defaultSetsInput.value, 10) || 1;

        if (!exerciseId) {
            alert("Please select an exercise.");
            return;
        }
        if (isNaN(defaultSets) || defaultSets < 1) {
            alert("Please enter a valid number for default sets.");
            return;
        }

        if (addedExercisesList.querySelector(`[data-exercise-id="${exerciseId}"]`)) {
            alert(`${exerciseName} is already in the list.`);
            return;
        }

        addExerciseToList(exerciseId, exerciseName, defaultSets);
        exerciseSelect.selectedIndex = 0; // Reset dropdown
    });

    // --- Function to Add Exercise Item ---
    function addExerciseToList(id, name, sets) {
        const index = addedExercisesList.children.length; // Index before adding

        const exerciseItem = document.createElement('div');
        exerciseItem.classList.add('added-exercise-item');
        exerciseItem.setAttribute('data-exercise-id', id);

        // Using the hidden '.Index' field
        exerciseItem.innerHTML = `
            <input type="hidden" name="Input.Exercises.Index" value="${index}" />
            <input type="hidden" name="Input.Exercises[${index}].ExerciseId" value="${id}">
            <span class="exercise-name">${escapeHtml(name)}</span>
            <label class="sets-label" for="sets-${index}">Sets:</label>
            <input type="number" min="1" value="${sets}" class="sets-input" name="Input.Exercises[${index}].Sets" id="sets-${index}">
            <button type="button" class="remove-exercise-btn">Remove</button>
        `;

        addedExercisesList.appendChild(exerciseItem);

        // Add listener to the *new* remove button
        const removeBtn = exerciseItem.querySelector('.remove-exercise-btn');
        removeBtn.addEventListener('click', function () {
            exerciseItem.remove();
            reIndexItems();
        });
    }

    // --- Add Listener for Existing Remove Buttons (on page load after validation fail) ---
    // Use event delegation on the list container for potentially better performance
    // and handling items added after initial load (though addExerciseToList handles new ones)
    addedExercisesList.addEventListener('click', function (event) {
        if (event.target && event.target.classList.contains('remove-exercise-btn')) {
            const itemToRemove = event.target.closest('.added-exercise-item');
            if (itemToRemove) {
                itemToRemove.remove();
                reIndexItems();
            }
        }
    });

    // --- Function to Re-index Items ---
    function reIndexItems() {
        const items = addedExercisesList.querySelectorAll('.added-exercise-item');
        items.forEach((item, newIndex) => {
            const indexInput = item.querySelector('input[name$=".Index"]');
            if (indexInput) {
                indexInput.value = newIndex;
            }

            item.querySelectorAll('input[name^="Input.Exercises["]').forEach(input => {
                const oldName = input.getAttribute('name');
                // Check if oldName is valid before trying to replace
                if (oldName && typeof oldName === 'string') {
                    const newName = oldName.replace(/\[.*?\]/, `[${newIndex}]`);
                    input.setAttribute('name', newName);

                    // Update associated label 'for' attribute if needed
                    if (input.id && input.id.startsWith('sets-')) {
                        const oldId = input.id;
                        const newId = `sets-${newIndex}`;
                        input.id = newId;
                        // Find label targeting the old ID
                        const label = item.querySelector(`label[for="${oldId}"]`);
                        if (label) {
                            label.setAttribute('for', newId);
                        }
                    }
                } else {
                    console.warn("Input with invalid name found during re-indexing:", input);
                }
            });
        });
    }

    // --- Basic HTML Escaping Function ---
    function escapeHtml(unsafe) {
        if (typeof unsafe !== 'string') {
            console.warn("escapeHtml called with non-string value:", unsafe);
            return '';
        }
        return unsafe
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
    }

    document.addEventListener('DOMContentLoaded', function () {
    ...

    // --- Muscle Dropdown Change Listener ---
    const muscleFilter = document.getElementById("muscleFilter");
    if (muscleFilter) {
        muscleFilter.addEventListener("change", function () {
            const muscleId = this.value;
            const searchInput = document.getElementById("exerciseNameInput");
            const searchTerm = searchInput ? searchInput.value : "";

            const url = new URL(window.location.href);
            url.searchParams.set("MuscleId", muscleId);
            if (searchTerm) {
                url.searchParams.set("SearchTerm", searchTerm);
            }
            window.location.href = url.toString();
        });
    }

}); 