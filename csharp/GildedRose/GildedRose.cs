using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    const string AgedBrie = "Aged Brie";
    const string Sulfuras = "Sulfuras, Hand of Ragnaros";
    const string BackstagePass = "Backstage passes to a TAFKAL80ETC concert";

    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            UpdateItem(item);
        }
    }

    static void UpdateItem(Item item)
    {
        // Sulfuras is legendary: never sold, never changes.
        if (item.Name == Sulfuras)
        {
            return;
        }

        if (item.Name == AgedBrie)
        {
            UpdateAgedBrie(item);
            return;
        }

        if (item.Name == BackstagePass)
        {
            UpdateBackstagePass(item);
            return;
        }

        UpdateNormalItem(item);
    }

    // Normal items lose one quality per day (two once expired), never below 0.
    static void UpdateNormalItem(Item item)
    {
        if (item.Quality > 0)
        {
            item.Quality--;
        }

        item.SellIn--;

        if (item.SellIn < 0 && item.Quality > 0)
        {
            item.Quality--;
        }
    }

    // Aged Brie increases in quality as it ages (twice as fast once expired),
    // capped at 50.
    static void UpdateAgedBrie(Item item)
    {
        if (item.Quality < 50)
        {
            item.Quality++;
        }

        item.SellIn--;

        if (item.SellIn < 0 && item.Quality < 50)
        {
            item.Quality++;
        }
    }

    // Backstage passes gain quality as the concert nears (+2 within 10 days,
    // +3 within 5), capped at 50, then drop to 0 once the concert has passed.
    static void UpdateBackstagePass(Item item)
    {
        if (item.Quality < 50)
        {
            item.Quality++;

            if (item.SellIn < 11 && item.Quality < 50)
            {
                item.Quality++;
            }

            if (item.SellIn < 6 && item.Quality < 50)
            {
                item.Quality++;
            }
        }

        item.SellIn--;

        if (item.SellIn < 0)
        {
            item.Quality = 0;
        }
    }
}
