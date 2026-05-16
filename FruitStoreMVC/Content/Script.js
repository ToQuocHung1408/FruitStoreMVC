<script>
  // Custom cursor
    const cursor = document.getElementById('cursor');
    const ring = document.getElementById('cursorRing');
  document.addEventListener('mousemove', e => {
        cursor.style.left = e.clientX + 'px';
    cursor.style.top = e.clientY + 'px';
    setTimeout(() => {
        ring.style.left = e.clientX + 'px';
    ring.style.top = e.clientY + 'px';
    }, 60);
  });
  document.querySelectorAll('a, button').forEach(el => {
        el.addEventListener('mouseenter', () => {
            cursor.style.width = '20px'; cursor.style.height = '20px';
            ring.style.width = '56px'; ring.style.height = '56px';
        });
    el.addEventListener('mouseleave', () => {
        cursor.style.width = '10px'; cursor.style.height = '10px';
    ring.style.width = '36px'; ring.style.height = '36px';
    });
  });

  // Tab switching
  document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
        });
  });

  // Scroll reveal
  const observer = new IntersectionObserver(entries => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                const cards = e.target.querySelectorAll ? e.target.querySelectorAll('.product-card') : [];
                cards.forEach((c, idx) => {
                    setTimeout(() => c.classList.add('visible'), idx * 120);
                });
                observer.unobserve(e.target);
            }
        });
  }, {threshold: 0.1 });
  document.querySelectorAll('.product-grid').forEach(g => observer.observe(g));

  // Nav shrink on scroll
  window.addEventListener('scroll', () => {
        document.querySelector('nav').style.padding =
        window.scrollY > 50 ? '14px 60px' : '22px 60px';
  });
</script>