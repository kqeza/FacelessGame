using System;
using UnityEngine;

/// <summary>Кнопки «Главное меню» и «Выход» на экранах концовки глав.</summary>
public static class FinaleMenuUi
{
    public static void AddStandardButtons(Transform parent, float menuY = -120f, float quitY = -190f)
    {
        GameMenuUi.EnsureEventSystem();

        GameMenuUi.CreateMenuButton(parent, "Главное меню", new Vector2(0f, menuY), new Vector2(300f, 48f), () =>
        {
            Time.timeScale = 1f;
            OfficePlayerLock.ForceUnlock();
            GameFlow.ReturnToMainMenu();
        });

        GameMenuUi.CreateMenuButton(parent, "Выход", new Vector2(0f, quitY), new Vector2(300f, 48f), () =>
        {
            Time.timeScale = 1f;
            OfficePlayerLock.ForceUnlock();
            GameFlow.QuitGame();
        });
    }
}
