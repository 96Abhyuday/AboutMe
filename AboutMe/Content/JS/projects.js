
        // Simple and reliable image error handling
        function handleImageError(imgElement, projectType) {
            console.log('Image failed to load:', imgElement.src);

            const container = imgElement.parentElement;
            const iconClass = getIconForProject(projectType);

            container.innerHTML = `
                <div class="project-placeholder">
                    <i class="${iconClass}"></i>
                </div>
            `;
        }

        function getIconForProject(projectType) {
            const icons = {
                'portfolio': 'fas fa-laptop-code',
                'voting': 'fas fa-vote-yea',
                'ecommerce': 'fas fa-shopping-cart',
                'task': 'fas fa-tasks',
                'default': 'fas fa-code'
            };

            return icons[projectType] || icons.default;
        }

        // Preload images and handle errors
        document.addEventListener('DOMContentLoaded', function () {
            const images = document.querySelectorAll('.project-image');

            images.forEach(img => {
                // Check if image is already broken
                if (!img.complete || img.naturalHeight === 0) {
                    const projectType = img.getAttribute('onerror').split("'")[3];
                    handleImageError(img, projectType);
                }

                // Add loading animation
                img.addEventListener('load', function () {
                    this.style.opacity = '0';
                    setTimeout(() => {
                        this.style.transition = 'opacity 0.5s ease';
                        this.style.opacity = '1';
                    }, 50);
                });
            });
        });