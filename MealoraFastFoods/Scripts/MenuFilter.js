$(document).ready(function () {
    var $grid = $('.grid').isotope({ itemSelector: '.col-sm-6', layoutMode: 'fitRows' });

    // Initialize active state from server querystring if any
    var initialFilter = '*';
    var urlParams = new URLSearchParams(window.location.search);
    if (urlParams.has('category')) {
        // find the li that has an anchor with matching href ending with the category id
        var cat = urlParams.get('category');
        var $anchor = $("#categoryFilter a[href*='category=" + cat + "']");
        if ($anchor.length) {
            $('#categoryFilter li').removeClass('active');
            $anchor.closest('li').addClass('active');
            initialFilter = $anchor.closest('li').attr('data-filter') || '*';
        }
    }
    $grid.isotope({ filter: initialFilter });

    // Bind click for client-side filtering; allow graceful fallback to server if JS disabled
    $('#categoryFilter').on('click', 'li a', function (e) {
        e.preventDefault();
        $('#categoryFilter li').removeClass('active');
        $(this).closest('li').addClass('active');
        var filterValue = $(this).closest('li').attr('data-filter') || '*';
        $grid.isotope({ filter: filterValue });
        // update browser URL without reloading
        var href = $(this).attr('href');
        if (history && history.replaceState) {
            history.replaceState(null, '', href);
        }
        return false;
    });
});
