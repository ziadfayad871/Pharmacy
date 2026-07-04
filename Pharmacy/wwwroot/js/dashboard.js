//==============================
// Monthly Sales
//==============================

const salesChart = new Chart(document.getElementById("salesChart"), {

    type: 'line',

    data: {

        labels: [

            "Jan",
            "Feb",
            "Mar",
            "Apr",
            "May",
            "Jun",
            "Jul",
            "Aug",
            "Sep",
            "Oct",
            "Nov",
            "Dec"

        ],

        datasets: [{

            label: "Sales",

            data: [

                1200,
                1900,
                3000,
                2500,
                4200,
                3800,
                5100,
                6200,
                7100,
                6800,
                7600,
                8900

            ],

            borderWidth: 3,

            tension: .4,

            fill: false

        }]
    }

});

//==============================
// Category Chart
//==============================

const categoryChart = new Chart(document.getElementById("categoryChart"), {

    type: 'doughnut',

    data: {

        labels: [
            "Painkillers",
            "Antibiotics",
            "Vitamins",
            "Diabetes",
            "Others"
        ],

        datasets: [{

            data: [
                30,
                20,
                15,
                18,
                17
            ]

        }]
    }

});