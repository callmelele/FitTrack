function toggleTabs(activeTab, inactiveTab = null) {
    if (inloggStatus !== "yes") {
        window.location.href = "/Home/LogIn";
        return;
    }

    const activeElement = document.getElementById(activeTab);

    if (activeElement.style.display === "block") {
        activeElement.style.display = "none";
    } else {
        activeElement.style.display = "block"; 
        if (inactiveTab) {
            const inactiveElement = document.getElementById(inactiveTab);
            inactiveElement.style.display = "none";  
        }
    }
}

document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("LoginTab").style.display = "none";

    document.querySelector("#udjwa").addEventListener("click", function () {
        toggleTabs("LoginTab");  
    });
});


document.addEventListener('DOMContentLoaded', () => {
    const navItems = document.querySelectorAll('.nav-item');

    navItems.forEach(item => {
        item.addEventListener('click', () => {
            navItems.forEach(nav => nav.classList.remove('active'));
            item.classList.add('active');
        });
    });
});


const themes = ['theme-light', 'theme-solarized', 'theme-nord', 'theme-dracula'];
let currentThemeIndex = 0;

function applyTheme(theme) {
    document.documentElement.className = theme;
    localStorage.setItem('theme', theme);
    document.getElementById('themeName').textContent = theme ? theme.replace('theme-', '') : 'dark';
}


function nextTheme() {
    currentThemeIndex = (currentThemeIndex + 1) % (themes.length + 1); 
    if (currentThemeIndex === 0) {
        applyTheme(''); 
    } else {
        applyTheme(themes[currentThemeIndex - 1]);
    }
}

document.addEventListener('DOMContentLoaded', () => {
    const saved = localStorage.getItem('theme');
    if (saved) {
        applyTheme(saved);
        currentThemeIndex = themes.indexOf(saved) + 1;
    }
});









let timer = 0;
let isTimerRunning = false;
let timerInterval;


const timerDisplay = document.getElementById('timerDisplay');
const toggleTimerBtn = document.getElementById('toggleTimerBtn');
const setsContainer = document.getElementById('setsContainer');
const exerciseName = document.getElementById('exerciseName');
const targetInfo = document.getElementById('targetInfo');
const prevBtn = document.getElementById('prevBtn');
const nextBtn = document.getElementById('nextBtn');
const exerciseCounter = document.getElementById('exerciseCounter');

function formatTime(sec) {
    const m = String(Math.floor(sec / 60)).padStart(2, '0');
    const s = String(sec % 60).padStart(2, '0');
    return `${m}:${s}`;
}

function updateTimer() {
    timerDisplay.textContent = formatTime(timer);
}

function toggleTimer() {
    if (isTimerRunning) {
        clearInterval(timerInterval);
        toggleTimerBtn.textContent = '▶️';
    } else {
        timerInterval = setInterval(() => {
            timer++;
            updateTimer();
        }, 1000);
        toggleTimerBtn.textContent = '⏸️';
    }
    isTimerRunning = !isTimerRunning;
}

function isSetLocked(index) {
    const currentSets = setsData[currentExerciseIndex];
    return !currentSets.slice(0, index).every(set => set.completed);
}

function toggleSet(index) {
    if (isSetLocked(index)) return;

    const currentSets = setsData[currentExerciseIndex];
    currentSets[index].completed = !currentSets[index].completed;
    renderSets();
}

function renderSets() {
    const currentExercise = exercises[currentExerciseIndex];
    const currentSets = setsData[currentExerciseIndex];

    setsContainer.innerHTML = '';
    currentSets.forEach((set, i) => {
        const locked = isSetLocked(i);
        const setDiv = document.createElement('div');
        setDiv.className = `SW-set-card ${set.completed ? 'completed' : ''} ${locked ? 'locked' : ''}`;

        const setInfo = document.createElement('div');
        setInfo.innerHTML = `<span>Set ${set.setNumber}</span><div>${currentExercise.weight}lbs × ${currentExercise.reps}</div>`;

        const setBtn = document.createElement('button');
        setBtn.className = `SW-set-btn ${set.completed ? 'completed' : locked ? 'locked' : 'inactive'}`;
        setBtn.innerHTML = locked ? '🔒' : '✔️';
        setBtn.disabled = locked;
        setBtn.onclick = () => toggleSet(i);

        setDiv.appendChild(setInfo);
        setDiv.appendChild(setBtn);
        setsContainer.appendChild(setDiv);
    });
}

updateTimer();
