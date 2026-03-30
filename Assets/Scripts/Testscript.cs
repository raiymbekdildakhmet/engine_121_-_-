using UnityEngine;

public class TestScript : MonoBehaviour
{
    // Массив с нашими кубиками — сюда мы перетащим Cube1, Cube2, Cube3
    public GameObject[] cubes;

    // Скорость движения кубиков
    public float speed = 5f;

    // Минимальное и максимальное значение по X и Z
    private float minValue = -5f;
    private float maxValue = 5f;

    void Update()
    {
        // Считываем нажатие клавиш WASD
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.W)) moveZ = 1f;
        if (Input.GetKey(KeyCode.S)) moveZ = -1f;
        if (Input.GetKey(KeyCode.A)) moveX = -1f;
        if (Input.GetKey(KeyCode.D)) moveX = 1f;

        // Перебираем каждый кубик в массиве и двигаем его
        foreach (GameObject cube in cubes)
        {
            // Берём текущую позицию кубика
            Vector3 position = cube.transform.position;

            // Прибавляем движение
            position.x += moveX * speed * Time.deltaTime;
            position.z += moveZ * speed * Time.deltaTime;

            // Ограничиваем позицию — кубик не выедет за -5 и 5
            position.x = Mathf.Clamp(position.x, minValue, maxValue);
            position.z = Mathf.Clamp(position.z, minValue, maxValue);

            // Применяем новую позицию к кубику
            cube.transform.position = position;
        }
    }
}