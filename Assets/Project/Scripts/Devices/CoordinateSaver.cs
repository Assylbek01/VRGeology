using System;
using System.Collections.Generic;
using UnityEngine;

public class CoordinateSaver : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private LocationCard cardPrefab;
    [SerializeField] private AudioSource savedSound;
    [SerializeField] private LocationUI[] locations;
    private List<LocationCard> cards = new List<LocationCard>();
    public event Action OnLocationsSaved;

    private void Awake()
    {
        foreach (LocationUI location in locations)
        {
            location.OnSelected += AddLocation;
        }
    }

    private void AddLocation(LocationUI locationUI)
    {
        LocationCard card = Instantiate(cardPrefab, container);
        cards.Add(card);
        card.SetNumber(cards.Count);
        card.SetCoordinates(locationUI.coordinates);
        locationUI.OnSelected -= AddLocation;

        savedSound.Play();

        if (locations.Length == cards.Count)
            OnLocationsSaved?.Invoke();
    }
}
