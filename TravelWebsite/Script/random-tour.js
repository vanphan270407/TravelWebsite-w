document.addEventListener("DOMContentLoaded", function () {
    var tourContainer = document.querySelector('.tour-list');

    if (tourContainer) {
        var tours = Array.from(tourContainer.children);

        // Thuật toán xáo trộn Fisher-Yates
        for (let i = tours.length - 1; i > 0; i--) {
            const j = Math.floor(Math.random() * (i + 1));
            [tours[i], tours[j]] = [tours[j], tours[i]];
        }

        // Xóa và thêm lại
        tourContainer.innerHTML = "";
        tours.forEach(function (tour) {
            tourContainer.appendChild(tour);
        });
    }
});