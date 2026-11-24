
    function changeTourImage(element) {

    var duongDanAnh = element.src;

    // Đổi ảnh lớn
    document.getElementById("mainTourImg").src = duongDanAnh;

    // Đổi background
    document.getElementById("heroWrapper").style.setProperty(
    "--bg-image",
    "url('" + duongDanAnh + "')"
    );
    }
