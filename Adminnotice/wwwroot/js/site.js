// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const bootstrap = window.bootstrap // Declare the bootstrap variable

document.addEventListener("DOMContentLoaded", () => {
  // Confirmación para botones de eliminar
  const deleteButtons = document.querySelectorAll("[data-confirm-delete]")
  deleteButtons.forEach((button) => {
    button.addEventListener("click", function (e) {
      const message = this.getAttribute("data-confirm-delete") || "¿Estás seguro de que deseas eliminar este elemento?"
      if (!confirm(message)) {
        e.preventDefault()
      }
    })
  })

  // Auto-hide alerts después de 5 segundos
  const alerts = document.querySelectorAll(".alert")
  alerts.forEach((alert) => {
    setTimeout(() => {
      const bsAlert = new bootstrap.Alert(alert)
      bsAlert.close()
    }, 5000)
  })

  // Tooltip initialization
  const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
  tooltipTriggerList.map((tooltipTriggerEl) => new bootstrap.Tooltip(tooltipTriggerEl))

  // Character counter for textareas
  const textareas = document.querySelectorAll("textarea[maxlength]")
  textareas.forEach((textarea) => {
    const maxLength = textarea.getAttribute("maxlength")
    const counter = document.createElement("small")
    counter.className = "form-text text-muted"
    counter.textContent = `0/${maxLength} caracteres`
    textarea.parentNode.appendChild(counter)

    textarea.addEventListener("input", function () {
      const currentLength = this.value.length
      counter.textContent = `${currentLength}/${maxLength} caracteres`

      if (currentLength > maxLength * 0.9) {
        counter.className = "form-text text-warning"
      } else {
        counter.className = "form-text text-muted"
      }
    })
  })
})

// Función para confirmar acciones
function confirmAction(message) {
  return confirm(message || "¿Estás seguro de que deseas realizar esta acción?")
}

// Función para mostrar loading en botones
function showButtonLoading(button, text = "Procesando...") {
  const originalText = button.textContent
  button.disabled = true
  button.innerHTML = `<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>${text}`

  return () => {
    button.disabled = false
    button.innerHTML = originalText
  }
}
// ===============================================
// FIX JAVASCRIPT PARA DROPDOWN DE USUARIO
// ===============================================

document.addEventListener('DOMContentLoaded', function () {
    console.log('🔧 Iniciando fix del dropdown de usuario...');

    // Seleccionar el dropdown del usuario (último en la navbar)
    const userDropdown = document.querySelector('.navbar-nav .nav-item.dropdown:last-child');

    if (userDropdown) {
        const dropdownToggle = userDropdown.querySelector('.nav-link.dropdown-toggle');
        const dropdownMenu = userDropdown.querySelector('.dropdown-menu');

        if (dropdownMenu && dropdownToggle) {
            console.log('✅ Dropdown de usuario encontrado, aplicando fixes...');

            // 1. Asegurar posicionamiento correcto inicial
            function setInitialPosition() {
                dropdownMenu.style.position = 'absolute';
                dropdownMenu.style.right = '0';
                dropdownMenu.style.left = 'auto';
                dropdownMenu.style.marginRight = '0';
                dropdownMenu.style.transform = 'none';
            }

            // 2. Verificar y ajustar posición cuando se abre
            function adjustDropdownPosition() {
                const rect = dropdownMenu.getBoundingClientRect();
                const viewportWidth = window.innerWidth;
                const rightEdge = rect.right;

                if (rightEdge > viewportWidth) {
                    const overflow = rightEdge - viewportWidth;
                    const currentRight = parseInt(dropdownMenu.style.right) || 0;
                    dropdownMenu.style.right = (currentRight + overflow + 20) + 'px';
                    console.log(`📏 Ajustando posición: overflow ${overflow}px`);
                }
            }

            // 3. Agregar clase especial para identificación
            userDropdown.classList.add('user-dropdown-fixed');

            // 4. Aplicar fix inicial
            setInitialPosition();

            // 5. Escuchar eventos de Bootstrap dropdown
            dropdownToggle.addEventListener('shown.bs.dropdown', function () {
                console.log('📂 Dropdown abierto, verificando posición...');
                setTimeout(adjustDropdownPosition, 10); // Pequeño delay para asegurar renderizado
            });

            dropdownToggle.addEventListener('hidden.bs.dropdown', function () {
                console.log('📁 Dropdown cerrado');
                // Resetear posición para próxima apertura
                setInitialPosition();
            });

            // 6. Ajustar en resize de ventana
            let resizeTimeout;
            window.addEventListener('resize', function () {
                clearTimeout(resizeTimeout);
                resizeTimeout = setTimeout(function () {
                    if (dropdownMenu.classList.contains('show')) {
                        setInitialPosition();
                        adjustDropdownPosition();
                    }
                }, 100);
            });

            // 7. Fix específico para móvil
            function handleMobileDropdown() {
                const isMobile = window.innerWidth < 992;

                if (isMobile) {
                    dropdownMenu.style.position = 'relative';
                    dropdownMenu.style.right = 'auto';
                    dropdownMenu.style.left = 'auto';
                    dropdownMenu.style.marginRight = 'auto';
                } else {
                    setInitialPosition();
                }
            }

            // Aplicar fix móvil inicial
            handleMobileDropdown();

            // Escuchar cambios de viewport
            window.addEventListener('resize', handleMobileDropdown);

            console.log('✅ Fix del dropdown de usuario completado');
        } else {
            console.warn('⚠️ No se encontró dropdown-menu o dropdown-toggle');
        }
    } else {
        console.warn('⚠️ No se encontró el dropdown de usuario');
    }
});

// ===============================================
// FUNCIÓN AUXILIAR PARA DEBUGGING
// ===============================================

function debugDropdown() {
    const userDropdown = document.querySelector('.navbar-nav .nav-item.dropdown:last-child');
    if (userDropdown) {
        const dropdownMenu = userDropdown.querySelector('.dropdown-menu');
        const rect = dropdownMenu.getBoundingClientRect();

        console.log('🔍 Debug del dropdown:', {
            isVisible: dropdownMenu.classList.contains('show'),
            position: {
                top: rect.top,
                right: rect.right,
                bottom: rect.bottom,
                left: rect.left,
                width: rect.width,
                height: rect.height
            },
            viewport: {
                width: window.innerWidth,
                height: window.innerHeight
            },
            overflow: {
                right: rect.right - window.innerWidth,
                left: rect.left
            },
            styles: {
                position: dropdownMenu.style.position,
                right: dropdownMenu.style.right,
                left: dropdownMenu.style.left,
                transform: dropdownMenu.style.transform
            }
        });
    }
}

// ===============================================
// SOLUCIÓN ALTERNATIVA CON OBSERVER
// ===============================================

// Observer para detectar cambios en el dropdown
const dropdownObserver = new MutationObserver(function (mutations) {
    mutations.forEach(function (mutation) {
        if (mutation.type === 'attributes' && mutation.attributeName === 'class') {
            const target = mutation.target;
            if (target.classList.contains('dropdown-menu') && target.closest('.navbar-nav .nav-item.dropdown:last-child')) {
                if (target.classList.contains('show')) {
                    setTimeout(function () {
                        const rect = target.getBoundingClientRect();
                        const viewportWidth = window.innerWidth;

                        if (rect.right > viewportWidth && window.innerWidth >= 992) {
                            const overflow = rect.right - viewportWidth;
                            target.style.right = (overflow + 20) + 'px';
                            console.log('🔄 Observer ajustó posición del dropdown');
                        }
                    }, 50);
                }
            }
        }
    });
});

// Iniciar observer cuando el DOM esté listo
document.addEventListener('DOMContentLoaded', function () {
    const userDropdownMenu = document.querySelector('.navbar-nav .nav-item.dropdown:last-child .dropdown-menu');
    if (userDropdownMenu) {
        dropdownObserver.observe(userDropdownMenu, {
            attributes: true,
            attributeFilter: ['class']
        });
    }
});