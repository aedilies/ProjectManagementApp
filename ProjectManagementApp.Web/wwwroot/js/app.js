const API_BASE = 'http://localhost:5192/api';
let selectedFiles = [];

class ProjectWizard {
    constructor() {
        this.currentStep = 1;
        this.projectData = {
            executorIds: []
        };
        this.init();
    }

    init() {
        this.bindEvents();
        this.initSearch();
        this.initFileUpload();
        this.updateProgressBar();
        this.updateStepIndicator();
        this.syncPriorityInputs();
    }

    bindEvents() {
        // Navigation
        document.querySelectorAll('.step').forEach(step => {
            step.addEventListener('click', (e) => {
                const stepNumber = parseInt(e.currentTarget.dataset.step);
                if (stepNumber < this.currentStep) {
                    this.goToStep(stepNumber);
                }
            });
        });

        // Next/Previous buttons
        document.querySelectorAll('.next-step').forEach(btn => {
            btn.addEventListener('click', (e) => {
                if (this.validateStep(this.currentStep)) {
                    const nextStep = parseInt(e.target.dataset.next);
                    this.goToStep(nextStep);
                }
            });
        });

        document.querySelectorAll('.prev-step').forEach(btn => {
            btn.addEventListener('click', (e) => {
                const prevStep = parseInt(e.target.dataset.prev);
                this.goToStep(prevStep);
            });
        });

        // Submit button
        document.getElementById('submitProject').addEventListener('click', () => {
            this.submitProject();
        });

        // Priority range sync
        document.getElementById('priorityRange').addEventListener('input', (e) => {
            document.getElementById('priority').value = e.target.value;
        });

        document.getElementById('priority').addEventListener('change', (e) => {
            document.getElementById('priorityRange').value = e.target.value;
        });
    }

    syncPriorityInputs() {
        const priorityRange = document.getElementById('priorityRange');
        const priorityInput = document.getElementById('priority');
        
        priorityRange.addEventListener('input', () => {
            priorityInput.value = priorityRange.value;
        });
        
        priorityInput.addEventListener('change', () => {
            if (priorityInput.value < 1) priorityInput.value = 1;
            if (priorityInput.value > 10) priorityInput.value = 10;
            priorityRange.value = priorityInput.value;
        });
    }

    goToStep(step) {
        // Hide all steps first
        document.querySelectorAll('.wizard-step').forEach(stepEl => {
            stepEl.classList.remove('active');
        });

        // Update steps
        document.querySelectorAll('.step').forEach(stepEl => {
            const stepNumber = parseInt(stepEl.dataset.step);
            stepEl.classList.remove('active');
            stepEl.classList.remove('completed');

            if (stepNumber === step) {
                stepEl.classList.add('active');
            } else if (stepNumber < step) {
                stepEl.classList.add('completed');
            }
        });

        // Show new step
        this.currentStep = step;
        document.querySelector(`.wizard-step[data-step="${step}"]`).classList.add('active');

        // Update navigation buttons
        this.updateNavigationButtons();
        this.updateProgressBar();
        this.updateStepIndicator();

        // Show/hide submit button
        const submitContainer = document.getElementById('submitContainer');
        const nextButtons = document.querySelectorAll('.next-step');

        if (step === 5) {
            submitContainer.style.display = 'block';
            nextButtons.forEach(btn => {
                btn.style.display = 'none';
            });
        } else {
            submitContainer.style.display = 'none';
            nextButtons.forEach(btn => {
                btn.style.display = 'inline-block';
            });
        }
    }

    updateProgressBar() {
        const progressBar = document.getElementById('progressBar');
        const percentage = ((this.currentStep - 1) / 4) * 100;
        progressBar.style.width = `${percentage}%`;
    }

    updateStepIndicator() {
        const stepIndicator = document.getElementById('stepIndicator');
        stepIndicator.textContent = `Step ${this.currentStep} of 5`;
    }

    updateNavigationButtons() {
        const prevButtons = document.querySelectorAll('.prev-step');
        const nextButtons = document.querySelectorAll('.next-step');
        
        // Update previous buttons
        prevButtons.forEach(btn => {
            btn.dataset.prev = this.currentStep - 1;
            if (this.currentStep === 1) {
                btn.disabled = true;
                btn.classList.add('disabled');
            } else {
                btn.disabled = false;
                btn.classList.remove('disabled');
            }
        });
        
        // Update next buttons
        nextButtons.forEach(btn => {
            btn.dataset.next = this.currentStep + 1;
            if (this.currentStep === 5) {
                btn.style.display = 'none';
            } else {
                btn.style.display = 'inline-block';
            }
        });
    }

    validateStep(step) {
        let isValid = true;
        let errorMessage = '';

        switch (step) {
            case 1:
                const name = document.getElementById('projectName').value;
                const startDate = document.getElementById('startDate').value;
                const endDate = document.getElementById('endDate').value;
                const priority = document.getElementById('priority').value;

                if (!name || !startDate || !endDate || !priority) {
                    errorMessage = 'Please fill all required fields';
                    isValid = false;
                } else if (new Date(startDate) >= new Date(endDate)) {
                    errorMessage = 'End date must be after start date';
                    isValid = false;
                }

                this.projectData.name = name;
                this.projectData.startDate = startDate;
                this.projectData.endDate = endDate;
                this.projectData.priority = parseInt(priority);
                break;

            case 2:
                const customer = document.getElementById('customerCompany').value;
                const executor = document.getElementById('executorCompany').value;

                if (!customer || !executor) {
                    errorMessage = 'Please fill all required fields';
                    isValid = false;
                }

                this.projectData.customerCompany = customer;
                this.projectData.executorCompany = executor;
                break;

            case 3:
                const leaderId = document.getElementById('leaderId').value;
                if (!leaderId) {
                    errorMessage = 'Please select a project leader';
                    isValid = false;
                }
                this.projectData.leaderId = parseInt(leaderId);
                break;

            case 4:
                // Executors are optional
                break;

            case 5:
                // Documents are optional
                break;
        }

        if (!isValid) {
            this.showToast('error', errorMessage);
        }

        return isValid;
    }

    showToast(type, message) {
        // Create toast element
        const toast = document.createElement('div');
        toast.className = `toast align-items-center text-white bg-${type === 'error' ? 'danger' : 'success'} border-0 position-fixed top-0 end-0 m-3`;
        toast.style.zIndex = '9999';
        toast.innerHTML = `
            <div class="d-flex">
                <div class="toast-body">
                    <i class="bi ${type === 'error' ? 'bi-exclamation-triangle' : 'bi-check-circle'} me-2"></i>
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        `;
        
        document.body.appendChild(toast);
        
        // Initialize and show toast
        const bsToast = new bootstrap.Toast(toast);
        bsToast.show();
        
        // Remove toast after it's hidden
        toast.addEventListener('hidden.bs.toast', () => {
            document.body.removeChild(toast);
        });
    }

    initSearch() {
        const leaderSearch = document.getElementById('leaderSearch');
        const executorSearch = document.getElementById('executorSearch');
        const showAllLeadersBtn = document.getElementById('showAllLeadersBtn');
        const showAllExecutorsBtn = document.getElementById('showAllExecutorsBtn');

        // Setup search for leaders
        this.setupSearch(leaderSearch, 'leaderResults', this.selectLeader.bind(this), 'leader');

        // Setup search for executors
        this.setupSearch(executorSearch, 'executorResults', this.selectExecutor.bind(this), 'executor');

        // Button to show all leaders
        showAllLeadersBtn.addEventListener('click', () => {
            this.showAllEmployees('leaderResults', this.selectLeader.bind(this));
        });

        // Button to show all executors
        showAllExecutorsBtn.addEventListener('click', () => {
            this.showAllEmployees('executorResults', this.selectExecutor.bind(this));
        });

        // Clear leader selection function
        window.clearLeaderSelection = () => {
            document.getElementById('leaderId').value = '';
            document.getElementById('leaderSearch').value = '';
            document.getElementById('selectedLeader').style.display = 'none';
        };
    }

    setupSearch(inputElement, resultsId, onSelect, type) {
        let debounceTimer;

        inputElement.addEventListener('input', (e) => {
            clearTimeout(debounceTimer);
            debounceTimer = setTimeout(() => {
                const query = e.target.value.trim();
                if (query.length > 0) {
                    this.searchEmployees(query, resultsId, onSelect);
                    this.showResults(resultsId);
                } else {
                    this.hideResults(resultsId);
                }
            }, 300);
        });

        inputElement.addEventListener('focus', (e) => {
            const query = e.target.value.trim();
            if (query.length > 0) {
                this.searchEmployees(query, resultsId, onSelect);
                this.showResults(resultsId);
            }
        });

        // Hide results when clicking outside
        document.addEventListener('click', (e) => {
            const resultsDiv = document.getElementById(resultsId);
            if (!e.target.closest(`#${inputElement.id}`) &&
                !e.target.closest(`#${resultsId}`) &&
                !e.target.closest(`#showAll${type.charAt(0).toUpperCase() + type.slice(1)}sBtn`)) {
                this.hideResults(resultsId);
            }
        });
    }

    showResults(resultsId) {
        const resultsDiv = document.getElementById(resultsId);
        if (resultsDiv.children.length > 0) {
            resultsDiv.style.display = 'block';
        }
    }

    hideResults(resultsId) {
        document.getElementById(resultsId).style.display = 'none';
    }

    async searchEmployees(query, resultsId, onSelect) {
        try {
            const response = await fetch(`${API_BASE}/employees/search?query=${encodeURIComponent(query)}`);
            if (!response.ok) throw new Error('Search failed');
            
            const employees = await response.json();
            this.displayEmployees(employees, resultsId, onSelect);
        } catch (error) {
            console.error('Search error:', error);
            this.displayError(resultsId, 'Error searching employees');
        }
    }

    async showAllEmployees(resultsId, onSelect) {
        try {
            const response = await fetch(`${API_BASE}/employees`);
            if (!response.ok) throw new Error('Failed to load employees');
            
            const employees = await response.json();
            this.displayEmployees(employees, resultsId, onSelect);
            this.showResults(resultsId);
        } catch (error) {
            console.error('Error loading employees:', error);
            this.displayError(resultsId, 'Error loading employees');
        }
    }

    displayEmployees(employees, resultsId, onSelect) {
        const resultsDiv = document.getElementById(resultsId);
        resultsDiv.innerHTML = '';

        if (employees.length === 0) {
            const noResults = document.createElement('div');
            noResults.className = 'search-item text-muted text-center';
            noResults.textContent = 'No employees found';
            resultsDiv.appendChild(noResults);
            return;
        }

        const displayEmployees = employees.slice(0, 10);

        displayEmployees.forEach(employee => {
            const div = document.createElement('div');
            div.className = 'search-item';
            div.innerHTML = `
            <div>
                <div class="employee-name">${employee.fullName}</div>
                <div class="employee-email">${employee.email}</div>
            </div>
        `;

            div.addEventListener('click', () => {
                onSelect(employee);
                this.hideResults(resultsId);
            });

            resultsDiv.appendChild(div);
        });
        if (employees.length > 10) {
            const moreResults = document.createElement('div');
            moreResults.className = 'search-item text-center text-primary';
            moreResults.innerHTML = `
            <small>Showing 10 of ${employees.length} results</small>
        `;
            resultsDiv.appendChild(moreResults);
        }
    }

    displayError(resultsId, message) {
        const resultsDiv = document.getElementById(resultsId);
        resultsDiv.innerHTML = `
            <div class="search-item text-danger">
                <i class="bi bi-exclamation-triangle me-2"></i> ${message}
            </div>
        `;
        this.showResults(resultsId);
    }

    selectLeader(employee) {
        document.getElementById('leaderId').value = employee.id;
        document.getElementById('leaderSearch').value = employee.fullName;

        // Update selected leader display
        document.getElementById('selectedLeaderName').textContent = employee.fullName;
        document.getElementById('selectedLeaderEmail').textContent = employee.email;
        document.getElementById('selectedLeader').style.display = 'block';

        this.showToast('success', `Selected ${employee.fullName} as project leader`);
    }

    selectExecutor(employee) {
        if (!this.projectData.executorIds.includes(employee.id)) {
            this.projectData.executorIds.push(employee.id);
            this.addExecutorToUI(employee);
            this.showToast('success', `Added ${employee.fullName} to team`);
        }
        document.getElementById('executorSearch').value = '';
        this.hideResults('executorResults');
    }

    addExecutorToUI(employee) {
        const executorsList = document.getElementById('executorsList');
        const noExecutorsMessage = document.getElementById('noExecutorsMessage');
        
        if (noExecutorsMessage) {
            noExecutorsMessage.style.display = 'none';
        }

        const executorCard = document.createElement('div');
        executorCard.className = 'selected-item';
        executorCard.id = `executor-${employee.id}`;
        executorCard.innerHTML = `
            <div class="selected-item-info">
                <h6>${employee.fullName}</h6>
                <p>${employee.email}</p>
            </div>
            <button type="button" class="btn btn-danger" onclick="wizard.removeExecutor(${employee.id})">
                <i class="bi bi-trash"></i>
            </button>
        `;

        executorsList.appendChild(executorCard);
    }

    removeExecutor(executorId) {
        // Remove from data
        this.projectData.executorIds = this.projectData.executorIds.filter(id => id !== executorId);

        // Remove from UI
        const executorElement = document.getElementById(`executor-${executorId}`);
        if (executorElement) {
            executorElement.remove();
        }

        // Show no executors message if empty
        const executorsList = document.getElementById('executorsList');
        const noExecutorsMessage = document.getElementById('noExecutorsMessage');
        if (executorsList.children.length === 0 && noExecutorsMessage) {
            noExecutorsMessage.style.display = 'block';
        }
    }

    initFileUpload() {
        const dropZone = document.getElementById('dropZone');
        const fileInput = document.getElementById('fileInput');
        const fileList = document.getElementById('fileList');

        dropZone.addEventListener('click', () => fileInput.click());

        dropZone.addEventListener('dragover', (e) => {
            e.preventDefault();
            dropZone.classList.add('dragover');
        });

        dropZone.addEventListener('dragleave', () => {
            dropZone.classList.remove('dragover');
        });

        dropZone.addEventListener('drop', (e) => {
            e.preventDefault();
            dropZone.classList.remove('dragover');
            this.handleFiles(e.dataTransfer.files);
        });

        fileInput.addEventListener('change', (e) => {
            this.handleFiles(e.target.files);
        });
    }

    handleFiles(files) {
        Array.from(files).forEach(file => {
            if (file.size > 10 * 1024 * 1024) {
                this.showToast('error', `File ${file.name} exceeds 10MB limit`);
                return;
            }

            selectedFiles.push(file);
            this.updateFileList();
            this.showToast('success', `Added ${file.name}`);
        });
    }

    updateFileList() {
        const fileList = document.getElementById('fileList');
        
        if (selectedFiles.length === 0) {
            fileList.innerHTML = '<div class="text-center py-4 text-muted">No files uploaded yet</div>';
            return;
        }

        fileList.innerHTML = '<h5 class="form-label mb-3">Uploaded Files</h5>';
        
        selectedFiles.forEach((file, index) => {
            const div = document.createElement('div');
            div.className = 'file-list-item';
            div.innerHTML = `
                <div class="d-flex align-items-center">
                    <i class="bi bi-file-earmark me-3" style="font-size: 1.5rem;"></i>
                    <div>
                        <div class="fw-semibold">${file.name}</div>
                        <div class="text-muted small">${this.formatFileSize(file.size)}</div>
                    </div>
                </div>
                <button type="button" class="btn btn-danger btn-sm" onclick="wizard.removeFile(${index})">
                    <i class="bi bi-trash"></i>
                </button>
            `;
            fileList.appendChild(div);
        });
    }

    removeFile(index) {
        const removedFile = selectedFiles[index];
        selectedFiles.splice(index, 1);
        this.updateFileList();
        this.showToast('info', `Removed ${removedFile.name}`);
    }

    formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }

    async submitProject() {
        try {
            document.getElementById('loading').style.display = 'flex';

            // Prepare project data
            const projectData = {
                name: this.projectData.name,
                customerCompany: this.projectData.customerCompany,
                executorCompany: this.projectData.executorCompany,
                startDate: new Date(this.projectData.startDate + 'T00:00:00').toISOString(),
                endDate: new Date(this.projectData.endDate + 'T23:59:59').toISOString(),
                priority: this.projectData.priority,
                leaderId: this.projectData.leaderId,
                executorIds: this.projectData.executorIds || []
            };

            console.log('Sending project data:', projectData);

            // Create project
            const projectResponse = await fetch(`${API_BASE}/projects`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                body: JSON.stringify(projectData)
            });

            if (!projectResponse.ok) {
                const errorData = await projectResponse.json().catch(() => ({}));
                throw new Error(errorData.error || `HTTP ${projectResponse.status}`);
            }

            const project = await projectResponse.json();
            console.log('Project created:', project);

            // Upload documents if any
            if (selectedFiles.length > 0) {
                for (const file of selectedFiles) {
                    try {
                        const formData = new FormData();
                        formData.append('file', file);

                        await fetch(`${API_BASE}/projects/${project.id}/documents`, {
                            method: 'POST',
                            body: formData
                        });
                    } catch (fileError) {
                        console.error('File upload error:', fileError);
                    }
                }
            }

            // Success
            document.getElementById('loading').style.display = 'none';

            // Show success modal
            const successModal = new bootstrap.Modal(document.getElementById('successModal'));
            successModal.show();

            // Remove resetForm function since we'll reload the page
            // Just show the modal

        } catch (error) {
            document.getElementById('loading').style.display = 'none';
            console.error('Full error:', error);
            this.showToast('error', 'Error: ' + error.message);
        }
    }


    resetForm() {
        // Force hide any remaining search results
        document.getElementById('leaderResults').innerHTML = '';
        document.getElementById('executorResults').innerHTML = '';

        // Hide file input
        document.getElementById('fileInput').value = '';

        // Clear any toast messages that might still be visible
        document.querySelectorAll('.toast').forEach(toast => {
            toast.remove();
        });

        this.projectData = { executorIds: [] };
        selectedFiles = [];

        // Reset form fields
        document.getElementById('projectName').value = '';
        document.getElementById('startDate').value = '';
        document.getElementById('endDate').value = '';
        document.getElementById('priority').value = '5';
        document.getElementById('priorityRange').value = '5';
        document.getElementById('customerCompany').value = '';
        document.getElementById('executorCompany').value = '';
        document.getElementById('leaderSearch').value = '';
        document.getElementById('leaderId').value = '';
        document.getElementById('selectedLeader').style.display = 'none';

        // Reset executors list
        const executorsList = document.getElementById('executorsList');
        executorsList.innerHTML = `
        <div class="text-center py-4 text-muted" id="noExecutorsMessage">
            <i class="bi bi-people display-6 mb-3"></i>
            <p>No team members added yet</p>
        </div>
    `;

        // Reset file list
        this.updateFileList();

        // Explicitly hide all steps except the first one
        document.querySelectorAll('.wizard-step').forEach(step => {
            step.classList.remove('active');
        });

        // Explicitly reset progress indicators
        document.querySelectorAll('.step').forEach(step => {
            step.classList.remove('active');
            step.classList.remove('completed');
        });

        // Reset to step 1
        this.currentStep = 1;

        // Show step 1
        document.querySelector('.wizard-step[data-step="1"]').classList.add('active');
        document.querySelector('.step[data-step="1"]').classList.add('active');

        // Update navigation buttons
        this.updateNavigationButtons();
        this.updateProgressBar();
        this.updateStepIndicator();

        // Hide submit button
        document.getElementById('submitContainer').style.display = 'none';

        // Show next button
        document.querySelectorAll('.next-step').forEach(btn => {
            btn.style.display = 'inline-block';
        });

        // Clear any search results
        document.getElementById('leaderResults').style.display = 'none';
        document.getElementById('executorResults').style.display = 'none';

        // Hide success modal if open
        const successModal = bootstrap.Modal.getInstance(document.getElementById('successModal'));
        if (successModal) {
            successModal.hide();
        }
    }
}

// Initialize wizard when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    window.wizard = new ProjectWizard();
    
    // Set default dates
    const today = new Date();
    const tomorrow = new Date(today);
    tomorrow.setDate(tomorrow.getDate() + 30);
    
    document.getElementById('startDate').valueAsDate = today;
    document.getElementById('endDate').valueAsDate = tomorrow;
});