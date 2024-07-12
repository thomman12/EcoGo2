using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Maps;
using System;
using System.Linq;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace EcoGo2
{
    public partial class MapPage : ContentPage
    {
        public MapPage()
        {
            InitializeComponent();
            InitializeMap();
        }

        private async void InitializeMap()
        {
            try
            {
                var location = await Geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(30)
                });

                if (location != null)
                {
                    MoveMapToLocation(location.Latitude, location.Longitude);
                    AddMarker(location.Latitude, location.Longitude, "Current Location");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Unable to get location: {ex.Message}", "OK");
            }
        }

        private async void OnSearchButtonPressed(object sender, EventArgs e)
        {
            var query = SearchBar.Text;
            if (!string.IsNullOrEmpty(query))
            {
                var location = await GetLocationFromQueryAsync(query);
                if (location.HasValue)
                {
                    MoveMapToLocation(location.Value.Latitude, location.Value.Longitude);
                    AddMarker(location.Value.Latitude, location.Value.Longitude, query);
                }
            }
        }


        private async Task<(double Latitude, double Longitude)?> GetLocationFromQueryAsync(string query)
        {
            try
            {
                var encodedQuery = Uri.EscapeDataString(query);
                var url = $"https://nominatim.openstreetmap.org/search?format=json&q={encodedQuery}&limit=1";

                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetStringAsync(url);
                    var results = JArray.Parse(response);

                    if (results.Any())
                    {
                        var firstResult = results.First();
                        var latitude = firstResult.Value<double>("lat");
                        var longitude = firstResult.Value<double>("lon");

                        // Check if the query contains both street and postcode
                        if (query.Contains(','))
                        {
                            // Perform a second search within the area to get a more accurate result
                            var specificLocation = await GetSpecificLocationAsync(query, latitude, longitude);
                            if (specificLocation.HasValue)
                            {
                                return specificLocation;
                            }
                        }

                        return (latitude, longitude);
                    }
                    else
                    {
                        await DisplayAlert("Location Not Found", "No matching location found", "OK");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Unable to get location: {ex.Message}", "OK");
            }
            return null;
        }

        private async Task<(double Latitude, double Longitude)?> GetSpecificLocationAsync(string query, double latitude, double longitude)
        {
            try
            {
                var parts = query.Split(',');
                var street = parts.FirstOrDefault()?.Trim();
                var postcode = parts.LastOrDefault()?.Trim();

                var encodedStreet = Uri.EscapeDataString(street);
                var encodedPostcode = Uri.EscapeDataString(postcode);

                // Search within a bounding box around the initial location
                var bbox = $"{longitude - 0.01},{latitude - 0.01},{longitude + 0.01},{latitude + 0.01}";
                var url = $"https://nominatim.openstreetmap.org/search?format=json&q={encodedStreet}+{encodedPostcode}&bounded=1&viewbox={bbox}";

                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetStringAsync(url);
                    var results = JArray.Parse(response);

                    if (results.Any())
                    {
                        var firstResult = results.First();
                        var specificLatitude = firstResult.Value<double>("lat");
                        var specificLongitude = firstResult.Value<double>("lon");

                        return (specificLatitude, specificLongitude);
                    }
                    else
                    {
                        await DisplayAlert("Location Not Found", "No matching location found within the area", "OK");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Unable to get specific location: {ex.Message}", "OK");
            }
            return null;
        }

        private void MoveMapToLocation(double latitude, double longitude)
        {
            var bbox = $"{longitude - 0.005},{latitude - 0.005},{longitude + 0.005},{latitude + 0.005}";
            MapWebView.Source = $"https://www.openstreetmap.org/export/embed.html?bbox={bbox}&layer=mapnik&marker={latitude},{longitude}";

        }

        private void AddMarker(double latitude, double longitude, string label)
        {
            var script = $"var marker = L.marker([{latitude}, {longitude}]).addTo(map).bindPopup('{label}');";
            MapWebView.Eval(script);
        }
    }
}

