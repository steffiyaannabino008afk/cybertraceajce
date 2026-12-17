(function () {
    "use strict";

    let selectedEvidenceFiles = [];
    let timelineCounter = 0;

    const categoryDisplayNames = {
        "phishing": "Phishing or suspicious messages",
        "financial-fraud": "Online financial fraud",
        "fake-website": "Fake websites or applications",
        "account-compromise": "Account compromise",
        "harassment": "Cyberbullying or online harassment",
        "identity-misuse": "Identity misuse or impersonation",
        "other": "Other cyber incident"
    };

    const impactDisplayNames = {
        "financial": "Financial loss",
        "privacy": "Privacy concern",
        "account": "Account access problem",
        "reputation": "Reputation-related concern",
        "emotional": "Emotional or personal impact",
        "none": "No known impact",
        "other": "Other impact"
    };

    const actionDisplayNames = {
        "contacted-platform": "Contacted the platform",
        "contacted-bank": "Contacted a bank or service provider",
        "changed-security": "Changed account security settings",
        "blocked-account": "Blocked or reported an account",
        "contacted-authority": "Contacted another authority",
        "no-action": "No action taken",
        "other": "Other"
    };

    window.goToStep = function (step) {
        document.querySelectorAll(".workflow-step").forEach(function (item) {
            item.hidden = true;
        });

        const target = document.getElementById("step" + step);
        if (target) {
            target.hidden = false;
        }

        document.getElementById("stepLabel").textContent = "STEP 0" + step + " OF 06";
        document.getElementById("progressFill").style.width = ((step / 6) * 100) + "%";

        window.scrollTo({ top: 0, behavior: "smooth" });
    };

    window.continueToDetails = function () {
        const selected = document.querySelectorAll('input[name="SelectedCategories"]:checked');
        const error = document.getElementById("categoryError");

        if (selected.length === 0) {
            error.hidden = false;
            return;
        }

        error.hidden = true;

        const container = document.getElementById("selectedCategories");
        container.innerHTML = "";

        const chosenValues = Array.from(selected).map(function (item) {
            const tag = document.createElement("span");
            tag.className = "selected-category";
            tag.textContent = categoryDisplayNames[item.value] || item.value;
            container.appendChild(tag);
            return item.value;
        });

        document.getElementById("phishingQuestions").hidden = !chosenValues.includes("phishing");
        document.getElementById("financialQuestions").hidden = !chosenValues.includes("financial-fraud");
        document.getElementById("fakeWebsiteQuestions").hidden = !chosenValues.includes("fake-website");
        document.getElementById("accountQuestions").hidden = !chosenValues.includes("account-compromise");
        document.getElementById("harassmentQuestions").hidden = !chosenValues.includes("harassment");
        document.getElementById("identityQuestions").hidden = !chosenValues.includes("identity-misuse");
        document.getElementById("otherQuestions").hidden = !chosenValues.includes("other");

        goToStep(4);
    };

    window.addTimelineEntry = function () {
        const container = document.getElementById("timelineEntriesContainer");
        const index = timelineCounter++;

        const row = document.createElement("div");
        row.className = "evidence-file-card timeline-entry-row";
        row.dataset.index = index;

        row.innerHTML =
            '<div class="d-flex justify-content-between align-items-center mb-2">' +
                '<strong class="small">Timeline Event</strong>' +
                '<button type="button" class="btn btn-sm secondary-button py-1 px-2 remove-timeline-btn">Remove</button>' +
            '</div>' +
            '<div class="row g-3">' +
                '<div class="col-sm-6">' +
                    '<label class="form-label small fw-semibold">Date</label>' +
                    '<input type="date" class="form-control timeline-date" name="TimelineEntries[' + index + '].EventDate">' +
                '</div>' +
                '<div class="col-sm-6">' +
                    '<label class="form-label small fw-semibold">Approximate time</label>' +
                    '<input type="text" class="form-control timeline-time" name="TimelineEntries[' + index + '].ApproximateTime" placeholder="Example: 10:15 AM">' +
                '</div>' +
                '<div class="col-12">' +
                    '<label class="form-label small fw-semibold">Description of the event</label>' +
                    '<textarea class="form-control timeline-desc" name="TimelineEntries[' + index + '].Description" rows="2" placeholder="Describe what happened at this point."></textarea>' +
                '</div>' +
            '</div>';

        row.querySelector(".remove-timeline-btn").addEventListener("click", function () {
            row.remove();
            reindexTimelineEntries();
        });

        container.appendChild(row);
    };

    function reindexTimelineEntries() {
        const rows = document.querySelectorAll("#timelineEntriesContainer .timeline-entry-row");
        rows.forEach(function (row, idx) {
            const dateInput = row.querySelector(".timeline-date");
            const timeInput = row.querySelector(".timeline-time");
            const descInput = row.querySelector(".timeline-desc");
            if (dateInput) dateInput.name = "TimelineEntries[" + idx + "].EventDate";
            if (timeInput) timeInput.name = "TimelineEntries[" + idx + "].ApproximateTime";
            if (descInput) descInput.name = "TimelineEntries[" + idx + "].Description";
        });
        timelineCounter = rows.length;
    }

    window.validateIncidentDetails = function () {
        const errors = [];

        const date = document.getElementById("incidentDate");
        const dateUnknown = document.getElementById("dateUnknown");
        const platformOption = document.getElementById("platformOption");
        const platformOtherName = document.getElementById("platformOtherName");
        const platformUnknown = document.getElementById("platformUnknown");
        const description = document.getElementById("incidentDescription");
        const impact = document.querySelectorAll('input[name="SelectedImpacts"]:checked');
        const status = document.querySelector('input[name="IncidentCurrentStatus"]:checked');
        const amount = document.getElementById("amountLost");

        if (!dateUnknown.checked && !date.value) {
            errors.push("Enter the incident date or select 'I don't know the incident date'.");
        }

        if (!platformUnknown.checked && !platformOption.value) {
            errors.push("Select a platform/service or check 'The platform or service is unknown'.");
        } else if (!platformUnknown.checked && platformOption.value === "Other" && !platformOtherName.value.trim()) {
            errors.push("Specify the other platform or service name.");
        }

        if (!description.value.trim() || description.value.trim().length < 10) {
            errors.push("Provide at least 10 characters describing what happened.");
        }

        if (impact.length === 0) {
            errors.push("Select at least one incident impact.");
        }

        if (!status) {
            errors.push("Select the current status of the incident.");
        }

        if (amount && amount.value && Number(amount.value) < 0) {
            errors.push("The approximate financial amount cannot be negative.");
        }

        const errorBox = document.getElementById("detailsError");
        const errorText = document.getElementById("detailsErrorText");

        if (errors.length > 0) {
            errorBox.hidden = false;
            errorText.textContent = errors.join(" ");
            errorBox.scrollIntoView({ behavior: "smooth", block: "center" });
            return;
        }

        errorBox.hidden = true;
        goToStep(5);
    };

    function renderEvidenceFiles() {
        const container = document.getElementById("evidenceFilesList");
        container.innerHTML = "";

        if (selectedEvidenceFiles.length === 0) {
            container.innerHTML = '<p class="text-muted">No files selected yet.</p>';
            return;
        }

        selectedEvidenceFiles.forEach(function (item, index) {
            const card = document.createElement("div");
            card.className = "evidence-file-card";

            const header = document.createElement("div");
            header.className = "d-flex justify-content-between align-items-start gap-2";

            const info = document.createElement("div");
            const name = document.createElement("strong");
            name.textContent = item.file.name;

            const meta = document.createElement("small");
            meta.className = "text-muted d-block";
            const ext = item.file.name.split(".").pop().toUpperCase();
            const sizeMb = (item.file.size / (1024 * 1024)).toFixed(2);
            meta.textContent = ext + " • " + sizeMb + " MB";

            info.appendChild(name);
            info.appendChild(meta);

            const removeButton = document.createElement("button");
            removeButton.type = "button";
            removeButton.className = "btn btn-sm secondary-button";
            removeButton.textContent = "Remove";
            removeButton.addEventListener("click", function () {
                selectedEvidenceFiles.splice(index, 1);
                renderEvidenceFiles();
            });

            header.appendChild(info);
            header.appendChild(removeButton);

            const label = document.createElement("label");
            label.className = "form-label small fw-semibold mt-3";
            label.textContent = "File description (optional)";

            const description = document.createElement("textarea");
            description.className = "form-control";
            description.rows = 2;
            description.placeholder = "Describe what this file shows.";
            description.value = item.description;
            description.addEventListener("input", function () {
                selectedEvidenceFiles[index].description = this.value;
            });

            card.appendChild(header);
            card.appendChild(label);
            card.appendChild(description);
            container.appendChild(card);
        });
    }

    function handleEvidenceSelection(event) {
        const input = event.target;
        const error = document.getElementById("evidenceError");

        error.hidden = true;
        error.textContent = "";

        const allowedExtensions = ["jpg", "jpeg", "png", "webp", "pdf", "txt", "mp4"];
        const maxFileSize = 25 * 1024 * 1024; // 25 MB
        const maxFiles = 5;
        const messages = [];

        Array.from(input.files).forEach(function (file) {
            const parts = file.name.split(".");
            const extension = parts.length > 1 ? parts.pop().toLowerCase() : "";

            if (!allowedExtensions.includes(extension)) {
                messages.push(file.name + ": File type not allowed.");
                return;
            }

            if (file.size === 0) {
                messages.push(file.name + ": File is empty.");
                return;
            }

            if (file.size > maxFileSize) {
                messages.push(file.name + ": File exceeds 25 MB limit.");
                return;
            }

            const duplicate = selectedEvidenceFiles.some(function (item) {
                return item.file.name === file.name &&
                       item.file.size === file.size &&
                       item.file.lastModified === file.lastModified;
            });

            if (duplicate) {
                messages.push(file.name + ": Already selected.");
                return;
            }

            if (selectedEvidenceFiles.length >= maxFiles) {
                messages.push("Maximum of 5 files allowed.");
                return;
            }

            selectedEvidenceFiles.push({
                file: file,
                description: ""
            });
        });

        if (messages.length > 0) {
            error.textContent = messages.join(" ");
            error.hidden = false;
        }

        input.value = "";
        renderEvidenceFiles();
    }

    window.continueFromEvidence = function () {
        const reason = document.getElementById("evidenceReason");
        const error = document.getElementById("evidenceReasonError");

        if (selectedEvidenceFiles.length === 0 && !reason.value) {
            error.hidden = false;
            return;
        }

        error.hidden = true;
        buildReviewSummary();
        goToStep(6);
    };

    function createReviewSection(title, stepNumber, rows) {
        const card = document.createElement("div");
        card.className = "evidence-file-card mb-3";

        const header = document.createElement("div");
        header.className = "d-flex justify-content-between align-items-center mb-2 pb-2 border-bottom";

        const heading = document.createElement("strong");
        heading.textContent = title;

        const editBtn = document.createElement("button");
        editBtn.type = "button";
        editBtn.className = "btn btn-sm secondary-button py-1 px-2";
        editBtn.textContent = "Edit";
        editBtn.addEventListener("click", function () {
            goToStep(stepNumber);
        });

        header.appendChild(heading);
        header.appendChild(editBtn);
        card.appendChild(header);

        rows.forEach(function (r) {
            const p = document.createElement("p");
            p.className = "small mb-1";
            const label = document.createElement("span");
            label.className = "text-muted fw-semibold";
            label.textContent = r.label + ": ";
            const val = document.createElement("span");
            val.textContent = r.value || "Not provided";
            p.appendChild(label);
            p.appendChild(val);
            card.appendChild(p);
        });

        return card;
    }

    function buildReviewSummary() {
        const container = document.getElementById("reviewSummaryContainer");
        container.innerHTML = "";

        // Step 1
        const method = document.querySelector('input[name="ReportMethod"]:checked')?.value || "anonymous";
        const step1Rows = [
            { label: "Method", value: method === "anonymous" ? "Anonymous report" : "Report with contact details" }
        ];
        if (method === "contact") {
            step1Rows.push({ label: "Name", value: document.getElementById("contactName").value.trim() });
            step1Rows.push({ label: "Email", value: document.getElementById("contactEmail").value.trim() });
            step1Rows.push({ label: "Phone", value: document.getElementById("contactPhone").value.trim() });
        }
        container.appendChild(createReviewSection("Step 1: Reporting Method", 1, step1Rows));

        // Step 2
        const subject = document.querySelector('input[name="ReportSubject"]:checked')?.value || "myself";
        const subjectLabels = {
            "myself": "Myself",
            "someone-else": "Someone else",
            "community": "A community or group"
        };
        const step2Rows = [{ label: "Subject", value: subjectLabels[subject] || subject }];
        if (subject === "someone-else") {
            step2Rows.push({ label: "Relationship", value: document.getElementById("subjectRelationship").value.trim() });
        } else if (subject === "community") {
            step2Rows.push({ label: "Community / Group", value: document.getElementById("communityGroupName").value.trim() });
        }
        container.appendChild(createReviewSection("Step 2: Reporting Subject", 2, step2Rows));

        // Step 3
        const categories = Array.from(document.querySelectorAll('input[name="SelectedCategories"]:checked'))
            .map(function (c) { return categoryDisplayNames[c.value] || c.value; });
        container.appendChild(createReviewSection("Step 3: Incident Categories", 3, [
            { label: "Categories", value: categories.join(", ") }
        ]));

        // Step 4
        const dateUnknown = document.getElementById("dateUnknown").checked;
        const incDate = dateUnknown ? "Unknown" : document.getElementById("incidentDate").value;
        const incTime = document.getElementById("incidentTime").value || "Not specified";
        const platformUnknown = document.getElementById("platformUnknown").checked;
        const platformVal = platformUnknown
            ? "Unknown"
            : (document.getElementById("platformOption").value === "Other"
                ? document.getElementById("platformOtherName").value.trim()
                : document.getElementById("platformOption").value);

        const impacts = Array.from(document.querySelectorAll('input[name="SelectedImpacts"]:checked'))
            .map(function (i) { return impactDisplayNames[i.value] || i.value; });
        const statusVal = document.querySelector('input[name="IncidentCurrentStatus"]:checked')?.value || "";
        const actions = Array.from(document.querySelectorAll('input[name="SelectedActionsTaken"]:checked'))
            .map(function (a) { return actionDisplayNames[a.value] || a.value; });

        const timelineRows = document.querySelectorAll("#timelineEntriesContainer .timeline-entry-row").length;

        container.appendChild(createReviewSection("Step 4: Incident Details", 4, [
            { label: "Date & Time", value: incDate + " (" + incTime + ")" },
            { label: "Platform / Service", value: platformVal },
            { label: "Description", value: document.getElementById("incidentDescription").value.trim() },
            { label: "Timeline Entries", value: timelineRows + " recorded" },
            { label: "Impact", value: impacts.join(", ") },
            { label: "Current Status", value: statusVal },
            { label: "Actions Taken", value: actions.length ? actions.join(", ") : "None selected" }
        ]));

        // Step 5
        const step5Rows = [];
        if (selectedEvidenceFiles.length > 0) {
            selectedEvidenceFiles.forEach(function (item, idx) {
                const sizeMb = (item.file.size / (1024 * 1024)).toFixed(2);
                const desc = item.description ? " — " + item.description : "";
                step5Rows.push({
                    label: "File " + (idx + 1),
                    value: item.file.name + " (" + sizeMb + " MB)" + desc
                });
            });
        } else {
            const reasonSel = document.getElementById("evidenceReason");
            const reasonText = reasonSel.options[reasonSel.selectedIndex]?.text || "No files attached";
            step5Rows.push({ label: "Evidence", value: "No files attached (" + reasonText + ")" });
        }
        container.appendChild(createReviewSection("Step 5: Evidence", 5, step5Rows));
    }

    function syncEvidenceToForm() {
        const submitInput = document.getElementById("evidenceSubmitInput");
        const descContainer = document.getElementById("evidenceDescriptionsContainer");
        descContainer.innerHTML = "";

        const dt = new DataTransfer();
        selectedEvidenceFiles.forEach(function (item) {
            dt.items.add(item.file);

            const hiddenDesc = document.createElement("input");
            hiddenDesc.type = "hidden";
            hiddenDesc.name = "EvidenceDescriptions";
            hiddenDesc.value = item.description || "";
            descContainer.appendChild(hiddenDesc);
        });
        submitInput.files = dt.files;
    }

    document.addEventListener("DOMContentLoaded", function () {
        const today = new Date();
        const localDate = new Date(today.getTime() - today.getTimezoneOffset() * 60000)
            .toISOString().split("T")[0];
        const dateEl = document.getElementById("incidentDate");
        if (dateEl) dateEl.max = localDate;

        // Toggle contact details in Step 1
        document.querySelectorAll('input[name="ReportMethod"]').forEach(function (radio) {
            radio.addEventListener("change", function () {
                const contactPanel = document.getElementById("contactDetailsFields");
                contactPanel.hidden = (this.value !== "contact");
            });
        });

        // Toggle subject contextual fields in Step 2
        document.querySelectorAll('input[name="ReportSubject"]').forEach(function (radio) {
            radio.addEventListener("change", function () {
                document.getElementById("someoneElseFields").hidden = (this.value !== "someone-else");
                document.getElementById("communityFields").hidden = (this.value !== "community");
            });
        });

        // Toggle unknown date
        document.getElementById("dateUnknown").addEventListener("change", function () {
            dateEl.disabled = this.checked;
            if (this.checked) dateEl.value = "";
        });

        // Toggle platform unknown & other
        const platformOption = document.getElementById("platformOption");
        const platformOtherWrap = document.getElementById("platformOtherWrap");
        const platformUnknown = document.getElementById("platformUnknown");

        platformOption.addEventListener("change", function () {
            platformOtherWrap.hidden = (this.value !== "Other");
        });

        platformUnknown.addEventListener("change", function () {
            platformOption.disabled = this.checked;
            if (this.checked) {
                platformOption.value = "";
                platformOtherWrap.hidden = true;
            }
        });

        // Selected option card styling
        document.querySelectorAll(".subject-option input").forEach(function (input) {
            input.addEventListener("change", function () {
                const group = input.closest(".subject-options");
                if (input.type === "radio") {
                    group.querySelectorAll(".subject-option").forEach(function (item) {
                        item.classList.remove("selected");
                    });
                }
                input.closest(".subject-option").classList.toggle("selected", input.checked);
            });
            if (input.checked) {
                input.closest(".subject-option").classList.add("selected");
            }
        });

        // Evidence picker
        const picker = document.getElementById("evidencePickerInput");
        if (picker) {
            picker.addEventListener("change", handleEvidenceSelection);
        }

        // Form submit handling
        const form = document.getElementById("incidentReportForm");
        if (form) {
            form.addEventListener("submit", function (e) {
                const confirmBox = document.getElementById("confirmAccuracy");
                const confirmError = document.getElementById("confirmError");

                if (!confirmBox.checked) {
                    e.preventDefault();
                    confirmError.hidden = false;
                    confirmBox.focus();
                    return;
                }

                confirmError.hidden = true;
                syncEvidenceToForm();

                const btn = document.getElementById("submitReportBtn");
                btn.disabled = true;
                btn.textContent = "Submitting report...";
            });
        }
    });
})();
