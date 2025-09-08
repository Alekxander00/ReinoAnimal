using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class EcosystemManager : MonoBehaviour
{
    // Poblaciones iniciales
    public int plantPopulation = 200;
    public int herbivorePopulation = 40;
    public int carnivorePopulation = 8;

    // Parámetros del modelo
    public float plantGrowthRate = 0.3f;
    public float plantConsumptionRate = 0.05f;
    public float herbivoreConversionEfficiency = 0.02f;
    public float herbivoreMortalityRate = 0.1f;
    public float herbivoreConsumptionRate = 0.02f;
    public float carnivoreConversionEfficiency = 0.01f;
    public float carnivoreMortalityRate = 0.1f;

    // Prefabs
    public GameObject plantPrefab;
    public GameObject herbivorePrefab;
    public GameObject carnivorePrefab;

    // Listas para llevar control de instancias
    private List<GameObject> plants = new List<GameObject>();
    private List<GameObject> herbivores = new List<GameObject>();
    private List<GameObject> carnivores = new List<GameObject>();

    // UI
    public TMP_Text statsText;

    // Tiempo de simulación
    public float stepTime = 1f;
    private float timer = 0f;

    void Start()
    {
        SpawnInitialPopulation();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= stepTime)
        {
            SimulateStep();
            UpdatePopulationVisuals();
            timer = 0f;
        }

        if (statsText != null)
        {
            statsText.text =
                $"Plantas: {plantPopulation}\n" +
                $"Herbivoros: {herbivorePopulation}\n" +
                $"Carnivoros: {carnivorePopulation}";
        }
    }

    void SimulateStep()
    {
        // Aplicar fórmulas
        float newPlants = plantPopulation + (plantGrowthRate * plantPopulation) - (plantConsumptionRate * herbivorePopulation);
        float newHerbivores = herbivorePopulation +
                              (herbivoreConversionEfficiency * plantConsumptionRate * herbivorePopulation) -
                              (herbivoreMortalityRate * herbivorePopulation) -
                              (herbivoreConsumptionRate * carnivorePopulation);
        float newCarnivores = carnivorePopulation +
                              (carnivoreConversionEfficiency * herbivoreConsumptionRate * carnivorePopulation) -
                              (carnivoreMortalityRate * carnivorePopulation);

        // Ajustar y redondear
        plantPopulation = Mathf.Max(0, Mathf.RoundToInt(newPlants));
        herbivorePopulation = Mathf.Max(0, Mathf.RoundToInt(newHerbivores));
        carnivorePopulation = Mathf.Max(0, Mathf.RoundToInt(newCarnivores));
    }

    void SpawnInitialPopulation()
    {
        for (int i = 0; i < plantPopulation; i++)
            plants.Add(Instantiate(plantPrefab, RandomPosition(), Quaternion.identity));

        for (int i = 0; i < herbivorePopulation; i++)
            herbivores.Add(Instantiate(herbivorePrefab, RandomPosition(), Quaternion.identity));

        for (int i = 0; i < carnivorePopulation; i++)
            carnivores.Add(Instantiate(carnivorePrefab, RandomPosition(), Quaternion.identity));
    }

    void UpdatePopulationVisuals()
    {
        UpdateList(plants, plantPrefab, plantPopulation);
        UpdateList(herbivores, herbivorePrefab, herbivorePopulation);
        UpdateList(carnivores, carnivorePrefab, carnivorePopulation);
    }

    void UpdateList(List<GameObject> list, GameObject prefab, int targetCount)
    {
        // Si hay menos instancias, crear más
        while (list.Count < targetCount)
        {
            var obj = Instantiate(prefab, RandomPosition(), Quaternion.identity);
            list.Add(obj);
        }

        // Si hay más instancias, eliminar las sobrantes
        while (list.Count > targetCount)
        {
            GameObject obj = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
            Destroy(obj);
        }
    }

    Vector3 RandomPosition()
    {
        float x = Random.Range(-10f, 10f);
        float y = Random.Range(-5f, 5f); 
        return new Vector3(x, y, 0f);
    }
}
