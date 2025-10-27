using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner1 : MonoBehaviour
{
    public GameObject objectToSpawn; // Ссылка на префаб объекта, который вы хотите создать
    public Transform spawnPoint; // Место, где вы хотите создать объект

    private float spawnInterval = 5.0f; // Интервал между созданием объектов
    private float timeSinceLastSpawn = 0.0f;

    private void Update()
    {
        // Обновляем таймер
        timeSinceLastSpawn += Time.deltaTime;

        // Если прошло 5 секунд, создаем объект и сбрасываем таймер
        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnObject();
            timeSinceLastSpawn = 0.0f;
        }
    }

    private void SpawnObject()
    {
        // Создаем новый экземпляр объекта objectToSpawn в позиции spawnPoint
        GameObject spawnedObject = Instantiate(objectToSpawn, spawnPoint.position, Quaternion.identity);
    }



}