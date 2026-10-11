document.querySelector("#getCountries_btn").addEventListener("click", async function () {
    // Handle the button click event
    var response = await fetch("countries");
    var responseBody = await response.text();
    document.querySelector("#countries").innerHTML = responseBody;
});