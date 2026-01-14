// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Автоматическая замена стандартных кнопок с confirm
// Ищет все формы с onsubmit="return confirm(...)"
document.addEventListener('DOMContentLoaded', () => {

    // Перехват форм с подтверждением
    document.querySelectorAll('form[onsubmit*="confirm"]').forEach(form => {
        let originalSubmit = form.getAttribute('onsubmit');
        // Извлекаем текст вопроса из confirm('Текст')
        let message = originalSubmit.match(/confirm\('([^']+)'\)/)?.[1] || "Вы уверены?";

        form.removeAttribute('onsubmit'); // Убираем старый обработчик

        form.addEventListener('submit', (e) => {
            e.preventDefault(); // Останавливаем отправку

            Swal.fire({
                title: 'Вы уверены?',
                text: message,
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#ff4b1f', // Красный градиент (первый цвет)
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Да, сделать это!',
                cancelButtonText: 'Отмена',
                background: '#fff',
                borderRadius: '15px'
            }).then((result) => {
                if (result.isConfirmed) {
                    form.submit(); // Отправляем форму, если нажали ДА
                }
            });
        });
    });

    // Красивые уведомления для TempData (Success/Error)
    // Эти блоки мы вставляли в Layout или Views (alert-success/danger)
    let successAlert = document.querySelector('.alert-success');
    if (successAlert) {
        Swal.fire({
            icon: 'success',
            title: 'Успешно!',
            text: successAlert.innerText.replace('x', '').trim(),
            timer: 3000,
            showConfirmButton: false
        });
        successAlert.style.display = 'none'; // Скрываем старый алерт
    }

    let errorAlert = document.querySelector('.alert-danger');
    if (errorAlert) {
        Swal.fire({
            icon: 'error',
            title: 'Ошибка',
            text: errorAlert.innerText.replace('x', '').trim()
        });
        errorAlert.style.display = 'none';
    }
});