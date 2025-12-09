using MonkeyApp.Models;

namespace MonkeyApp.Services;

public class MonkeyService
{
    public List<Monkey> GetMonkeys()
    {
        return new List<Monkey>
        {
            new Monkey
            {
                Name = "Baboon",
                Location = "Africa & Asia",
                Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/baboon.jpg",
                Details = "Baboons are African and Arabian Old World monkeys belonging to the genus Papio, part of the subfamily Cercopithecinae.",
                IsFavorite = false
            },
            new Monkey
            {
                Name = "Capuchin Monkey",
                Location = "Central & South America",
                Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/capuchin.jpg",
                Details = "The capuchin monkeys are New World monkeys of the subfamily Cebinae. They are readily identified as the 'organ grinder' monkey.",
                IsFavorite = false
            },
            new Monkey
            {
                Name = "Blue Monkey",
                Location = "Central and East Africa",
                Image = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/bluemonkey.jpg",
                Details = "The blue monkey or diademed monkey is a species of Old World monkey native to Central and East Africa.",
                IsFavorite = false
            }
        };
    }
}
