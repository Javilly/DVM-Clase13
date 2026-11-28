using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#elif UNITY_IOS && !UNITY_EDITOR
using Unity.Notifications.iOS;
#endif

public sealed class Notificaciones : MonoBehaviour
{
    public Text estado;
    public Button pedirPermiso;
    private const string Canal = "clase13";
    private const int IdAndroid = 13;
    private const string IdIOS = "clase13_recordatorio";

    public void SolicitarPermiso() => StartCoroutine(PedirPermiso());

    private IEnumerator PedirPermiso()
    {
        pedirPermiso.interactable = false;
#if UNITY_ANDROID && !UNITY_EDITOR
        var solicitud = new PermissionRequest();
        while (solicitud.Status == PermissionStatus.RequestPending) yield return null;
        estado.text = "Permiso Android: " + solicitud.Status;
#elif UNITY_IOS && !UNITY_EDITOR
        using (var solicitud = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Sound, false))
        {
            while (!solicitud.IsFinished) yield return null;
            estado.text = solicitud.Granted ? "Permiso concedido." : "Permiso no concedido.";
        }
#else
        estado.text = "Probá los permisos en Android o iOS.";
#endif
        pedirPermiso.interactable = true;
        yield break;
    }

    public void Programar()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel
        {
            Id = Canal,
            Name = "Recordatorios",
            Description = "Notificaciones de la práctica Clase13",
            Importance = Importance.Default
        });
        AndroidNotificationCenter.CancelNotification(IdAndroid);
        AndroidNotificationCenter.SendNotificationWithExplicitID(new AndroidNotification
        {
            Title = "Clase13",
            Text = "Pasaron 10 segundos.",
            FireTime = DateTime.Now.AddSeconds(10)
        }, Canal, IdAndroid);
#elif UNITY_IOS && !UNITY_EDITOR
        iOSNotificationCenter.RemoveScheduledNotification(IdIOS);
        iOSNotificationCenter.ScheduleNotification(new iOSNotification
        {
            Identifier = IdIOS,
            Title = "Clase13",
            Body = "Pasaron 10 segundos.",
            ShowInForeground = true,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Sound,
            Trigger = new iOSNotificationTimeIntervalTrigger { TimeInterval = TimeSpan.FromSeconds(10) }
        });
#else
        estado.text = "Probá la programación en Android o iOS.";
        return;
#endif
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        estado.text = "Solicitada para dentro de 10 segundos.";
#endif
    }

    public void Cancelar()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidNotificationCenter.CancelNotification(IdAndroid);
#elif UNITY_IOS && !UNITY_EDITOR
        iOSNotificationCenter.RemoveScheduledNotification(IdIOS);
        iOSNotificationCenter.RemoveDeliveredNotification(IdIOS);
#else
        estado.text = "Probá la cancelación en Android o iOS.";
        return;
#endif
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        estado.text = "Notificación cancelada.";
#endif
    }
}
