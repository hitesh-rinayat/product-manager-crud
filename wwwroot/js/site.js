// Site-wide JavaScript
console.log('Product Management System Loaded');

// Image preview on URL input
document.addEventListener('DOMContentLoaded', function() {
    const imageUrlInput = document.getElementById('imageUrl');
    if (imageUrlInput) {
        imageUrlInput.addEventListener('blur', function() {
            const url = this.value;
            const previewImg = document.getElementById('previewImg');
            if (previewImg && url) {
                previewImg.src = url;
                previewImg.style.display = 'block';
                previewImg.onerror = function() {
                    this.style.display = 'none';
                };
            }
        });
    }
});
