using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerDie : MonoBehaviour {
    void OnCollisionEnter(Collision target){
        if (target.gameObject.tag == "Deadly" || target.gameObject.tag == "Enemy") {
            Die();
        }
    }

    void Die(){
        Destroy (gameObject);
        //Application.LoadLevel(Application.loadedLevel); //untuk unity 4
        //SceneManager.LoadScene(1); //unity 5 pakai ini, tapi daftarin dulu scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //bisa tau posisi level sekarang
    }
}