using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport : MonoBehaviour
{
    // Variabel public untuk menyimpan nama scene tujuan
    public string sceneName;

    // Fungsi ini akan terpanggil ketika player memasuki area trigger
    void OnTriggerEnter(Collider other) {
        // Periksa apakah objek yang masuk adalah Player
        if (other.CompareTag("Player")) {
            // Periksa apakah nama scene sudah diisi
            if (!string.IsNullOrEmpty(sceneName)) {
                // Pindah ke scene yang ditentukan
                SceneManager.LoadScene(sceneName);
            } else {
                Debug.LogWarning("Nama scene belum diatur!");
            }
        }
    }
}
