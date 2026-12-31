// Example: Sidebar toggle with "S" key
document.addEventListener("DOMContentLoaded", function () {
    const sidebar = document.getElementById("sidebar");

    document.addEventListener("keydown", (e) => {
        if (e.key.toLowerCase() === "s") {
            sidebar.classList.toggle("d-none");
        }
    });
});
