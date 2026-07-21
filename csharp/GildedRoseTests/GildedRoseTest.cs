using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

// Characterization tests: these pin the CURRENT behavior of UpdateQuality so a
// refactor that changes observable behavior fails here precisely, rather than
// only surfacing as a large approval-snapshot / golden-master diff.
public class GildedRoseTest
{
    const string Brie = "Aged Brie";
    const string Sulfuras = "Sulfuras, Hand of Ragnaros";
    const string Backstage = "Backstage passes to a TAFKAL80ETC concert";

    static Item AfterOneUpdate(string name, int sellIn, int quality)
    {
        var items = new List<Item> { new Item { Name = name, SellIn = sellIn, Quality = quality } };
        new GildedRose(items).UpdateQuality();
        return items[0];
    }

    [Fact]
    public void KeepsItemNameUnchanged()
    {
        var Items = new List<Item> { new Item { Name = "foo", SellIn = 0, Quality = 0 } };
        GildedRose app = new GildedRose(Items);
        app.UpdateQuality();
        Assert.Equal("foo", Items[0].Name);
    }

    // --- Normal items ---

    [Fact]
    public void NormalItem_LowersSellInAndQualityByOne_BeforeSellDate()
    {
        var item = AfterOneUpdate("+5 Dexterity Vest", sellIn: 10, quality: 20);
        Assert.Equal(9, item.SellIn);
        Assert.Equal(19, item.Quality);
    }

    [Fact]
    public void NormalItem_DegradesTwiceAsFast_AfterSellDate()
    {
        var item = AfterOneUpdate("+5 Dexterity Vest", sellIn: 0, quality: 10);
        Assert.Equal(-1, item.SellIn);
        Assert.Equal(8, item.Quality);
    }

    [Fact]
    public void Quality_IsNeverNegative()
    {
        var item = AfterOneUpdate("+5 Dexterity Vest", sellIn: 0, quality: 0);
        Assert.Equal(0, item.Quality);
    }

    // --- Aged Brie ---

    [Fact]
    public void AgedBrie_IncreasesInQuality_AsItAges()
    {
        var item = AfterOneUpdate(Brie, sellIn: 2, quality: 0);
        Assert.Equal(1, item.SellIn);
        Assert.Equal(1, item.Quality);
    }

    [Fact]
    public void AgedBrie_IncreasesTwiceAsFast_AfterSellDate()
    {
        var item = AfterOneUpdate(Brie, sellIn: 0, quality: 10);
        Assert.Equal(12, item.Quality);
    }

    [Fact]
    public void Quality_NeverExceedsFifty()
    {
        var item = AfterOneUpdate(Brie, sellIn: 2, quality: 50);
        Assert.Equal(50, item.Quality);
    }

    // --- Sulfuras (legendary: never sold, never changes) ---

    [Fact]
    public void Sulfuras_NeverChanges_BeforeSellDate()
    {
        var item = AfterOneUpdate(Sulfuras, sellIn: 0, quality: 80);
        Assert.Equal(0, item.SellIn);
        Assert.Equal(80, item.Quality);
    }

    [Fact]
    public void Sulfuras_NeverChanges_AfterSellDate()
    {
        var item = AfterOneUpdate(Sulfuras, sellIn: -1, quality: 80);
        Assert.Equal(-1, item.SellIn);
        Assert.Equal(80, item.Quality);
    }

    // --- Backstage passes ---

    [Theory]
    [InlineData(15, 20, 21)] // more than 10 days out: +1
    [InlineData(10, 20, 22)] // 10 days or less: +2
    [InlineData(5, 20, 23)]  // 5 days or less: +3
    public void Backstage_IncreasesFaster_AsConcertApproaches(int sellIn, int quality, int expected)
    {
        var item = AfterOneUpdate(Backstage, sellIn, quality);
        Assert.Equal(expected, item.Quality);
    }

    // The tier thresholds are exclusive: at exactly 11 days out the pass still
    // gains only +1, and at exactly 6 days it gains +2 (not +3). Pins the precise
    // `< 11` / `< 6` boundaries so an off-by-one refactor is caught here.
    [Theory]
    [InlineData(11, 20, 21)] // just outside the 10-day tier: +1
    [InlineData(6, 20, 22)]  // just outside the 5-day tier: +2
    public void Backstage_TierThresholdsAreExclusive(int sellIn, int quality, int expected)
    {
        var item = AfterOneUpdate(Backstage, sellIn, quality);
        Assert.Equal(expected, item.Quality);
    }

    [Fact]
    public void Backstage_DropsToZero_AfterConcert()
    {
        var item = AfterOneUpdate(Backstage, sellIn: 0, quality: 30);
        Assert.Equal(0, item.Quality);
    }

    [Fact]
    public void Backstage_Quality_CapsAtFifty()
    {
        var item = AfterOneUpdate(Backstage, sellIn: 10, quality: 49);
        Assert.Equal(50, item.Quality);
    }

    // --- Conjured (feature not yet implemented) ---
    // Pins CURRENT behavior: the Conjured item degrades like a normal item (by 1),
    // NOT twice as fast. This documents the known gap against the spec and is the
    // test we will deliberately flip when the Conjured feature is implemented.
    [Fact]
    public void Conjured_CurrentlyDegradesLikeANormalItem()
    {
        var item = AfterOneUpdate("Conjured Mana Cake", sellIn: 3, quality: 6);
        Assert.Equal(2, item.SellIn);
        Assert.Equal(5, item.Quality);
    }
}
