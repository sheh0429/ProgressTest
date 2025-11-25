using System.Collections.ObjectModel;

namespace ProgressTest;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Artwork> Artworks { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Artworks = new ObservableCollection<Artwork>
        {
            // Vangogh Art
            new Artwork { Title = "The Yellow House", Price = "$1,920,000", ImageName = "art1.jpg", CardHeight = 220 },
            new Artwork { Title = "Pink Peach Trees", Price = "$950,000", ImageName = "art2.jpg", CardHeight = 180 },
            new Artwork { Title = "A Wheatfield with Cypresses", Price = "$2,500,000", ImageName = "art3.jpg", CardHeight = 200 },
            new Artwork { Title = "Starry Night Over the Rhône", Price = "$3,100,000", ImageName = "art4.jpg", CardHeight = 240 },
            new Artwork { Title = "Sunflowers", Price = "$1,200,000", ImageName = "art5.jpg", CardHeight = 190 },
            new Artwork { Title = "A Wheatfield with Cypresses", Price = "$800,000", ImageName = "art6.jpg", CardHeight = 210 },
            new Artwork { Title = "The Starry Night", Price = "$1,500,000", ImageName = "art7.jpg", CardHeight = 180 }
        };

        BindingContext = this;
    }
}