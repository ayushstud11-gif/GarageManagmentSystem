// Sidebar Active Menu

document.addEventListener("DOMContentLoaded", function () {

    const links = document.querySelectorAll(".sidebar ul li a");

    links.forEach(link => {

        if (link.href === window.location.href) {

            links.forEach(x => x.classList.remove("active"));

            link.classList.add("active");

        }

    });

});


// Current Time

function updateTime() {

    const now = new Date();

    const options = {

        weekday: 'long',

        year: 'numeric',

        month: 'short',

        day: 'numeric',

        hour: '2-digit',

        minute: '2-digit'

    };

    const clock = document.getElementById("currentTime");

    if (clock)

        clock.innerHTML = now.toLocaleString('en-IN', options);

}

setInterval(updateTime, 1000);

updateTime();


// Dashboard Card Hover

const cards = document.querySelectorAll(".dashboard-card");

cards.forEach(card => {

    card.addEventListener("mouseenter", () => {

        card.style.transform = "translateY(-6px)";

    });

    card.addEventListener("mouseleave", () => {

        card.style.transform = "translateY(0px)";

    });

});


// Counter Animation

const counters = document.querySelectorAll(".counter");

counters.forEach(counter => {

    const update = () => {

        const target = +counter.getAttribute("data-target");

        const count = +counter.innerText;

        const speed = target / 40;

        if (count < target) {

            counter.innerText = Math.ceil(count + speed);

            setTimeout(update, 20);

        }

        else {

            counter.innerText = target;

        }

    };

    update();

});