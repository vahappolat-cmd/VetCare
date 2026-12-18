// VetCare istemci tarafı yardımcı betikleri (Toast bildirimleri ve onay modalı)
$(function () {
    // TempData ile gelen Bootstrap 5 Toast bildirimlerini otomatik göster
    document.querySelectorAll(".vet-toast").forEach(function (toastEl) {
        const toast = bootstrap.Toast.getOrCreateInstance(toastEl, { delay: 5000 });
        toast.show();
    });

    // Global silme / iptal onay modalı yönetimi
    let pendingForm = null;
    const modalEl = document.getElementById("confirmDeleteModal");
    if (modalEl) {
        const confirmModal = bootstrap.Modal.getOrCreateInstance(modalEl);
        const $modalTitle = $("#confirmDeleteModalLabel");
        const $modalMessage = $("#confirmDeleteModalMessage");
        const $confirmBtn = $("#confirmDeleteModalSubmit");

        $(document).on("submit", "form[data-confirm-message]", function (e) {
            if ($(this).data("confirmed") === true) {
                return true;
            }
            e.preventDefault();
            pendingForm = this;

            const message = $(this).data("confirm-message") || "Bu işlemi gerçekleştirmek istediğinize emin misiniz?";
            const title = $(this).data("confirm-title") || "İşlem Onayı";
            const buttonText = $(this).data("confirm-button") || "Evet, Onayla";
            const buttonClass = $(this).data("confirm-button-class") || "btn-danger";

            $modalTitle.text(title);
            $modalMessage.text(message);
            $confirmBtn
                .text(buttonText)
                .removeClass("btn-danger btn-warning btn-primary btn-secondary")
                .addClass(buttonClass);

            confirmModal.show();
            return false;
        });

        $confirmBtn.on("click", function () {
            if (pendingForm) {
                const formToSubmit = pendingForm;
                pendingForm = null;
                $(formToSubmit).data("confirmed", true);
                confirmModal.hide();
                formToSubmit.submit();
            }
        });

        modalEl.addEventListener("hidden.bs.modal", function () {
            pendingForm = null;
        });
    }
});
