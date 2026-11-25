
document.addEventListener("DOMContentLoaded", function () {

    // Lấy dữ liệu từ HTML
    var chartDataDiv = document.getElementById("chartData");
    var canvasElement = document.getElementById("myChart");

    if (!chartDataDiv || !canvasElement) {
        console.error("Không tìm thấy chartData hoặc myChart!");
        return;
    }

    // Kiểm tra thư viện Chart.js
    if (typeof Chart === "undefined") {
        console.error("Chart.js chưa được tải!");
        return;
    }

    try {
        // Đọc dữ liệu JSON
        var rawLabels = chartDataDiv.getAttribute("data-labels");
        var rawValues = chartDataDiv.getAttribute("data-values");

        var xValues = rawLabels ? JSON.parse(rawLabels) : [];
        var yValues = rawValues ? JSON.parse(rawValues) : [];

        console.log("Labels:", xValues);
        console.log("Values:", yValues);

        // Kiểm tra dữ liệu
        if (!xValues.length || !yValues.length) {
            console.error("Dữ liệu biểu đồ đang trống!");
            return;
        }

        if (xValues.length !== yValues.length) {
            console.error("Số lượng nhãn và dữ liệu không khớp!");
            return;
        }

        var barColors = [
            "#378ADD", "#378ADD", "#378ADD",
            "#1D9E75", "#1D9E75", "#1D9E75",
            "#D85A30", "#D85A30"
        ];

        // Vẽ biểu đồ
        new Chart(canvasElement, {
            type: "bar",

            data: {
                labels: xValues,
                datasets: [{
                    label: "Số lượng tour",
                    data: yValues,
                    backgroundColor: xValues.map(
                        function (_, index) {
                            return barColors[index % barColors.length];
                        }
                    ),
                    borderWidth: 1
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,

                legend: {
                    display: false
                },

                scales: {
                    yAxes: [{
                        ticks: {
                            beginAtZero: true,
                            stepSize: 1
                        }
                    }]
                }
            }
        });

    } catch (error) {
        console.error("Lỗi khi hiển thị biểu đồ:", error);
    }

});
