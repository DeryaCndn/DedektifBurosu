
const settingsButton = document.getElementById("settingsButton");
const menuPanel = document.querySelector(".menu-panel");

settingsButton.addEventListener("click", function () {
    menuPanel.style.display =
        menuPanel.style.display === "block" ? "none" : "block";
});

// VAKA PENCERELERİ
const caseModal = document.getElementById("caseModal");
const investigationModal = document.getElementById("investigationModal");

const closeCaseModal = document.getElementById("closeCaseModal");
const closeInvestigation = document.getElementById("closeInvestigation");

const modalImage = document.getElementById("modalImage");
const modalCaseNumber = document.getElementById("modalCaseNumber");
const modalCaseTitle = document.getElementById("modalCaseTitle");
const modalCaseDescription = document.getElementById("modalCaseDescription");

const openCaseButton = document.getElementById("openCaseButton");

const investigationImage = document.getElementById("investigationImage");
const investigationNumber = document.getElementById("investigationNumber");
const investigationTitle = document.getElementById("investigationTitle");
const investigationDescription = document.getElementById("investigationDescription");
const investigationStatus = document.getElementById("investigationStatus");
const investigationPriority = document.getElementById("investigationPriority");

// TANIKLAR
const witnessList = document.getElementById("witnessList");
const witnessDataElement = document.getElementById("witnessData");

const allWitnesses = witnessDataElement
    ? JSON.parse(witnessDataElement.textContent)
    : [];

// NOT DEFTERİ
const detectiveNotes = document.getElementById("detectiveNotes");
const notesSaveStatus = document.getElementById("notesSaveStatus");

let selectedCase = null;

// TANIKLARI SEÇİLEN VAKAYA GÖRE GÖSTER
function loadWitnesses(caseId) {

    witnessList.innerHTML = "";

    const caseWitnesses = allWitnesses.filter(function (witness) {
        return witness.caseId === Number(caseId);
    });

    if (caseWitnesses.length === 0) {
        witnessList.innerHTML = `
            <p class="no-witnesses">
                Bu dosyada henüz kayıtlı tanık bulunmuyor.
            </p>
        `;
        return;
    }

    caseWitnesses.forEach(function (witness) {

        const witnessCard = document.createElement("div");
        witnessCard.className = "witness-card";

        const image = document.createElement("img");
        image.src = witness.image || "/images/LockedRoom.jpe";
        image.alt = witness.name;

        const details = document.createElement("div");
        details.className = "witness-details";

        const name = document.createElement("h3");
        name.textContent = witness.name;

        const description = document.createElement("p");
        description.textContent = witness.description;

        const statement = document.createElement("p");
        statement.textContent = "İFADE: " + witness.statement;

        details.appendChild(name);
        details.appendChild(description);
        details.appendChild(statement);

        witnessCard.appendChild(image);
        witnessCard.appendChild(details);

        witnessList.appendChild(witnessCard);
    });
}

// TÜM VAKA KARTLARI
const caseFiles = document.querySelectorAll(".case-file");

caseFiles.forEach(function (caseFile) {

    caseFile.addEventListener("click", function () {

        // BOŞ DOSYA KUTULARINI AÇMA
        if (caseFile.dataset.isEmpty === "true") {
            return;
        }

        selectedCase = caseFile;

        modalCaseNumber.textContent =
            "VAKA NO: " + String(caseFile.dataset.id).padStart(3, "0");

        modalCaseTitle.textContent =
            caseFile.dataset.title.toUpperCase();

        modalCaseDescription.textContent =
            caseFile.dataset.description;

        modalImage.src =
            caseFile.dataset.image || "/images/LockedRoom.jpe";

        caseModal.style.display = "flex";
    });

});

// DOSYAYI AÇ
openCaseButton.addEventListener("click", function () {

    if (selectedCase === null) return;

    investigationNumber.textContent =
        "VAKA NO: " + String(selectedCase.dataset.id).padStart(3, "0");

    investigationTitle.textContent =
        selectedCase.dataset.title.toUpperCase();

    investigationDescription.textContent =
        selectedCase.dataset.description;

    investigationImage.src =
        selectedCase.dataset.image || "/images/LockedRoom.jpe";

    investigationStatus.textContent =
        "DOSYA DURUMU: " + selectedCase.dataset.status;

    investigationPriority.textContent =
        "ÖNCELİK: " + selectedCase.dataset.priority;

    // SEÇİLEN VAKANIN TANIKLARINI YÜKLE
    loadWitnesses(selectedCase.dataset.id);

    // SEÇİLEN VAKANIN NOTLARINI YÜKLE
    detectiveNotes.value =
        localStorage.getItem("detectiveNotes_" + selectedCase.dataset.id) || "";

    notesSaveStatus.textContent = "Notlarınız otomatik kaydedilir.";

    caseModal.style.display = "none";
    investigationModal.style.display = "flex";
});

// NOTLARI OTOMATİK KAYDET
detectiveNotes.addEventListener("input", function () {

    if (selectedCase === null) return;

    localStorage.setItem(
        "detectiveNotes_" + selectedCase.dataset.id,
        detectiveNotes.value
    );

    notesSaveStatus.textContent = "Notlar kaydedildi.";
});

// VAKA ÖZETİNİ KAPAT
closeCaseModal.addEventListener("click", function () {
    caseModal.style.display = "none";
});

// SORUŞTURMAYI KAPAT
closeInvestigation.addEventListener("click", function () {
    investigationModal.style.display = "none";
});

// PENCERE DIŞINA TIKLAYINCA KAPAT
caseModal.addEventListener("click", function (event) {
    if (event.target === caseModal) {
        caseModal.style.display = "none";
    }
});

investigationModal.addEventListener("click", function (event) {
    if (event.target === investigationModal) {
        investigationModal.style.display = "none";
    }
});
