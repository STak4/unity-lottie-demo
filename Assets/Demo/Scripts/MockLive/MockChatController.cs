using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MockChatController : MonoBehaviour
{
    [SerializeField] private MockChatItem chatItemPrefab;
    [SerializeField] private ChatTextFromCsvProvider textProvider;
    [SerializeField] private Transform chatParent;
    
    private List<MockChatItem> spawnedItems = new List<MockChatItem>();
    private float _remain = 0f;

    void Update()
    {
        _remain -= Time.deltaTime;
        if (_remain <= 0f)
        {
            Spawn();
            _remain = Random.Range(0.25f, 1f);
        }
    }

    public void Spawn()
    {
        var item = Instantiate(chatItemPrefab, chatParent);
        item.Initialize(textProvider.GetRandomText());
        spawnedItems.Add(item);
    }
}
