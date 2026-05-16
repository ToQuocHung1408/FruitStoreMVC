// giohang.js  —  Session-based cart interactions
// Biến urlCapNhat / urlXoa / urlXoaHet được khai báo inline trong View

/* ── Toast ─────────────────────────────────────────────────── */
function showToast(msg, isError) {
    var t = document.getElementById('gh-toast');
    t.textContent = msg;
    t.className = 'gh-toast show' + (isError ? ' error' : '');
    clearTimeout(t._timer);
    t._timer = setTimeout(function () { t.classList.remove('show'); }, 2800);
}

/* ── Đổi số lượng qua nút +/- ──────────────────────────────── */
function doiSoLuong(maSP, delta) {
    var input = document.getElementById('qty-' + maSP);
    var val = Math.round((parseFloat(input.value) + delta) * 2) / 2; // làm tròn 0.5
    val = Math.max(0.5, Math.min(val, parseFloat(input.max)));
    input.value = val;
    capNhatSoLuong(maSP);
}

/* ── Gọi AJAX cập nhật số lượng ────────────────────────────── */
function capNhatSoLuong(maSP) {
    var soLuong = parseFloat(document.getElementById('qty-' + maSP).value);
    if (isNaN(soLuong) || soLuong < 0.5) return;

    $.post(urlCapNhat, { maSP: maSP, soLuong: soLuong }, function (res) {
        if (res.success) {
            document.getElementById('total-' + maSP).textContent = res.thanhTien + '₫';
            document.getElementById('tam-tinh').textContent = res.tamTinh + '₫';
            document.getElementById('tong-cong').textContent = res.tongCong + '₫';
        } else {
            showToast(res.message, true);
        }
    }).fail(function () {
        showToast('Lỗi kết nối. Vui lòng thử lại.', true);
    });
}

/* ── Xoá 1 sản phẩm ────────────────────────────────────────── */
function xoaSanPham(maSP) {
    var row = document.getElementById('row-' + maSP);

    // Fade out trước
    row.style.transition = 'opacity .3s, transform .3s';
    row.style.opacity = '0';
    row.style.transform = 'translateX(20px)';

    setTimeout(function () {
        $.post(urlXoa, { maSP: maSP }, function (res) {
            if (res.success) {
                row.remove();

                document.getElementById('tam-tinh').textContent = res.tamTinh + '₫';
                document.getElementById('tong-cong').textContent = res.tongCong + '₫';

                // Cập nhật badge header nếu có
                var badge = document.getElementById('cart-badge');
                if (badge) badge.textContent = res.soMuc;

                if (res.isEmpty) {
                    location.reload();   // hiện màn hình giỏ trống
                } else {
                    showToast('✓ Đã xoá sản phẩm');
                }
            } else {
                // Rollback animation
                row.style.opacity = '1';
                row.style.transform = 'none';
                showToast(res.message, true);
            }
        }).fail(function () {
            row.style.opacity = '1';
            row.style.transform = 'none';
            showToast('Lỗi kết nối. Vui lòng thử lại.', true);
        });
    }, 300);
}

/* ── Xoá toàn bộ giỏ ───────────────────────────────────────── */
function xoaTatCa() {
    if (!confirm('Bạn có chắc muốn xoá toàn bộ giỏ hàng?')) return;

    $.post(urlXoaHet, function (res) {
        if (res.success) location.reload();
    }).fail(function () {
        showToast('Lỗi kết nối. Vui lòng thử lại.', true);
    });
}