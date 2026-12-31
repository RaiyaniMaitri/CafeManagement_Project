
class CafeDashboard {
    constructor() {
        this.currentSection = 'dashboard';
        this.init();
    }

    init() {
        this.setupNavigation();
        this.setupEventListeners();
        this.updateTimestamp();
        this.startTimeUpdater();
    }

    setupNavigation() {
        const navLinks = document.querySelectorAll('.cafe-nav-link');

        navLinks.forEach(link => {
            link.addEventListener('click', (e) => {
                e.preventDefault();
                const section = link.getAttribute('data-section');
                this.switchSection(section);
            });
        });
    }

    switchSection(section) {
        // Remove active class from all nav links
        document.querySelectorAll('.cafe-nav-link').forEach(link => {
            link.classList.remove('active');
        });

        // Add active class to clicked nav link
        document.querySelector(`[data-section="${section}"]`).classList.add('active');

        this.currentSection = section;

        // Here you could implement different content for different sections
        // For now, we'll just show a simple notification
        if (section !== 'dashboard') {
            this.showNotification(`Switched to ${section.charAt(0).toUpperCase() + section.slice(1)} section`);
        }
    }

    setupEventListeners() {
        // Process order buttons
        document.querySelectorAll('.btn-cafe-orange').forEach(button => {
            if (button.textContent.trim() === 'Process') {
                button.addEventListener('click', (e) => {
                    this.processOrder(e.target);
                });
            }
        });

        // Check-in buttons
        document.querySelectorAll('.btn-cafe-blue').forEach(button => {
            if (button.textContent.trim() === 'Check In') {
                button.addEventListener('click', (e) => {
                    this.checkInReservation(e.target);
                });
            }
        });

        // Seat now buttons
        document.querySelectorAll('.btn-cafe-purple').forEach(button => {
            if (button.textContent.trim() === 'Seat Now') {
                button.addEventListener('click', (e) => {
                    this.seatCustomer(e.target);
                });
            }
        });

        // Logout button
        document.querySelector('.btn-outline-secondary').addEventListener('click', () => {
            this.logout();
        });
    }

    processOrder(button) {
        const orderItem = button.closest('.order-item');
        const orderNumber = orderItem.querySelector('.fw-semibold').textContent;

        // Animate button
        button.innerHTML = '<i class="bi bi-check-circle me-1"></i>Processed';
        button.classList.remove('btn-cafe-orange');
        button.classList.add('btn-success');
        button.disabled = true;

        this.showNotification(`${orderNumber} has been processed successfully!`);

        // Remove order after animation
        setTimeout(() => {
            orderItem.style.opacity = '0';
            orderItem.style.transform = 'translateX(100%)';
            setTimeout(() => {
                orderItem.remove();
                this.updateOrderCount();
            }, 300);
        }, 1500);
    }

    checkInReservation(button) {
        const reservationItem = button.closest('.reservation-item');
        const customerName = reservationItem.querySelector('.fw-semibold').textContent;

        // Animate button
        button.innerHTML = '<i class="bi bi-check-circle me-1"></i>Checked In';
        button.classList.remove('btn-cafe-blue');
        button.classList.add('btn-success');
        button.disabled = true;

        this.showNotification(`${customerName} has been checked in successfully!`);

        // Remove reservation after animation
        setTimeout(() => {
            reservationItem.style.opacity = '0';
            reservationItem.style.transform = 'translateX(-100%)';
            setTimeout(() => {
                reservationItem.remove();
                this.updateReservationCount();
            }, 300);
        }, 1500);
    }

    seatCustomer(button) {
        const waitlistItem = button.closest('.col-md-6');
        const customerName = waitlistItem.querySelector('h6').textContent;

        // Animate button
        button.innerHTML = '<i class="bi bi-check-circle me-1"></i>Seated';
        button.classList.remove('btn-cafe-purple');
        button.classList.add('btn-success');
        button.disabled = true;

        this.showNotification(`${customerName} has been seated successfully!`);

        // Remove from waitlist after animation
        setTimeout(() => {
            waitlistItem.style.opacity = '0';
            waitlistItem.style.transform = 'scale(0.8)';
            setTimeout(() => {
                waitlistItem.remove();
                this.updateWaitlistCount();
            }, 300);
        }, 1500);
    }

    updateOrderCount() {
        const orderCount = document.querySelectorAll('.order-item').length;
        const countElement = document.querySelector('.col-lg-3:first-child .fw-bold');
        countElement.textContent = orderCount;

        // Animate count update
        countElement.style.color = 'var(--cafe-green)';
        setTimeout(() => {
            countElement.style.color = '';
        }, 1000);
    }

    updateReservationCount() {
        const reservationCount = document.querySelectorAll('.reservation-item').length;
        const countElement = document.querySelector('.col-lg-3:nth-child(2) .fw-bold');
        countElement.textContent = reservationCount;

        // Animate count update
        countElement.style.color = 'var(--cafe-green)';
        setTimeout(() => {
            countElement.style.color = '';
        }, 1000);
    }

    updateWaitlistCount() {
        const waitlistCount = document.querySelectorAll('.cafe-purple-light-bg').length;
        const countElement = document.querySelector('.col-lg-3:nth-child(3) .fw-bold');
        countElement.textContent = waitlistCount;

        // Animate count update
        countElement.style.color = 'var(--cafe-green)';
        setTimeout(() => {
            countElement.style.color = '';
        }, 1000);
    }

    showNotification(message) {
        // Create notification element
        const notification = document.createElement('div');
        notification.className = 'alert alert-success alert-dismissible fade show position-fixed';
        notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        notification.innerHTML = `
            <i class="bi bi-check-circle me-2"></i>
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;

        document.body.appendChild(notification);

        // Auto remove after 3 seconds
        setTimeout(() => {
            if (notification.parentNode) {
                notification.remove();
            }
        }, 3000);
    }

    updateTimestamp() {
        const now = new Date();
        const timeString = now.toLocaleTimeString('en-US', {
            hour12: false,
            hour: '2-digit',
            minute: '2-digit'
        });

        // Update any timestamp elements if needed
        console.log(`Dashboard updated at ${timeString}`);
    }

    startTimeUpdater() {
        // Update time left every minute
        setInterval(() => {
            this.updateShiftTime();
        }, 60000);
    }

    updateShiftTime() {
        const now = new Date();
        const shiftEnd = new Date();
        shiftEnd.setHours(16, 0, 0, 0); // 4:00 PM

        if (now < shiftEnd) {
            const timeDiff = shiftEnd - now;
            const hours = Math.floor(timeDiff / (1000 * 60 * 60));
            const minutes = Math.floor((timeDiff % (1000 * 60 * 60)) / (1000 * 60));

            const timeLeftElement = document.querySelector('.col-lg-3:last-child .fw-bold');
            timeLeftElement.textContent = `${hours}h ${minutes}m`;
        }
    }

    logout() {
        if (confirm('Are you sure you want to logout?')) {
            this.showNotification('Logging out...');
            setTimeout(() => {
                // In a real app, this would redirect to login page
                alert('Logout functionality would redirect to login page');
            }, 1000);
        }
    }
}

// Initialize dashboard when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    new CafeDashboard();
});

// Add some nice loading animation
window.addEventListener('load', () => {
    document.body.style.opacity = '0';
    document.body.style.transition = 'opacity 0.3s ease';

    setTimeout(() => {
        document.body.style.opacity = '1';
    }, 100);
});