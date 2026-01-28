function showSection(id) {
    document.querySelectorAll('.section').forEach(sec => {
        sec.classList.remove('active');
    });
    document.getElementById(id).classList;
}

// Add Project
function addProject() {
    let title = document.getElementById('projectTitle').value;
    let desc = document.getElementById('projectDesc').value;

    if (title === "" || desc === "") {
        alert("Please fill all fields");
        return;
    }

    let li = document.createElement('li');
    li.innerHTML = `<strong>${title}</strong><br>${desc}`;
    document.getElementById('projectList').appendChild(li);

    document.getElementById('projectTitle').value = "";
    document.getElementById('projectDesc').value = "";
}

// Add Skill
function addSkill() {
    let skill = document.getElementById('skillName').value;
    let skillicon = document.getElementById('skillicon').value;

    if (skill === "" || skillicon === "") {
        alert("Enter skill name and skill icon name");
        return;
    }

    let li = document.createElement('li');
    let iconli = document.createElement('li');
    li.textContent = skill;
    iconli.textContent = skillicon;
    document.getElementById('skillList').appendChild(li);
    document.getElementById('skillList').appendChild(iconli);

    document.getElementById('skillName').value = "";
    document.getElementById('skillicon').value = "";
}
