using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public sealed class Tienda : MonoBehaviour
{
    private const string Coins = "coins_100";
    private const string Ads = "remove_ads";

    public Text resumen;
    public Text estado;
    public Button comprarMonedas;
    public Button quitarAnuncios;

    private int monedas;
    private bool sinAnuncios;
#if UNITY_EDITOR
    private StoreController tienda;
    private bool lista;
    private bool comprando;
#endif

    private void Start()
    {
        monedas = PlayerPrefs.GetInt(Coins);
        sinAnuncios = PlayerPrefs.GetInt(Ads) != 0;
        Actualizar();
#if UNITY_EDITOR
        Conectar();
#else
        estado.text = "Compras de práctica disponibles en Unity Editor.";
#endif
    }

#if UNITY_EDITOR
    private async void Conectar()
    {
        estado.text = "Conectando a Fake Store…";
        try
        {
            tienda = UnityIAPServices.StoreController();
            tienda.OnStoreDisconnected += Desconectada;
            tienda.OnProductsFetched += ProductosCargados;
            tienda.OnProductsFetchFailed += ErrorCatalogo;
            tienda.OnPurchasePending += EntregarCompra;
            tienda.OnPurchaseFailed += CompraFallida;
            tienda.OnPurchaseConfirmed += CompraConfirmada;
            await tienda.Connect();
            if (this == null) return;
            tienda.FetchProducts(new List<ProductDefinition>
            {
                new ProductDefinition(Coins, ProductType.Consumable),
                new ProductDefinition(Ads, ProductType.NonConsumable)
            });
        }
        catch (Exception error)
        {
            if (this != null) estado.text = error.Message;
        }
    }

    private void ProductosCargados(List<Product> productos)
    {
        lista = true;
        estado.text = "Fake Store lista.";
        Actualizar();
    }

    private void ErrorCatalogo(ProductFetchFailed error)
    {
        estado.text = "No se pudo cargar el catálogo: " + error.FailureReason;
    }

    private void Desconectada(StoreConnectionFailureDescription error)
    {
        lista = false;
        comprando = false;
        estado.text = "Fake Store desconectada.";
        Actualizar();
    }

    private void CompraFallida(FailedOrder compra)
    {
        comprando = false;
        estado.text = "Compra fallida: " + compra.FailureReason;
        Actualizar();
    }

    private void EntregarCompra(PendingOrder compra)
    {
        // Guardamos la recompensa antes de confirmar el pedido.
        string clave = "pedido_" + compra.Info.TransactionID;
        if (!PlayerPrefs.HasKey(clave))
        {
            foreach (var item in compra.CartOrdered.Items())
            {
                switch (item.Product.definition.id)
                {
                    case Coins: monedas += 100 * item.Quantity; break;
                    case Ads: sinAnuncios = true; break;
                }
            }
            PlayerPrefs.SetInt(Coins, monedas);
            PlayerPrefs.SetInt(Ads, sinAnuncios ? 1 : 0);
            PlayerPrefs.SetInt(clave, 1);
            PlayerPrefs.Save();
        }
        Actualizar();
        tienda.ConfirmPurchase(compra);
    }

    private void CompraConfirmada(Order compra)
    {
        comprando = false;
        estado.text = compra is FailedOrder ? "Falló la confirmación." : "Compra de prueba confirmada.";
        Actualizar();
    }

    private void Comprar(string id)
    {
        if (!lista || comprando) return;
        comprando = true;
        estado.text = "Procesando compra de prueba…";
        Actualizar();
        tienda.PurchaseProduct(id);
    }

    private void OnDestroy()
    {
        if (tienda == null) return;
        tienda.OnStoreDisconnected -= Desconectada;
        tienda.OnProductsFetched -= ProductosCargados;
        tienda.OnProductsFetchFailed -= ErrorCatalogo;
        tienda.OnPurchasePending -= EntregarCompra;
        tienda.OnPurchaseFailed -= CompraFallida;
        tienda.OnPurchaseConfirmed -= CompraConfirmada;
    }
#endif

    public void ComprarMonedas()
    {
#if UNITY_EDITOR
        Comprar(Coins);
#endif
    }

    public void QuitarAnuncios()
    {
#if UNITY_EDITOR
        if (!sinAnuncios) Comprar(Ads);
#endif
    }

    private void Actualizar()
    {
        resumen.text = $"Monedas: {monedas}\nAnuncios: {(sinAnuncios ? "desactivados" : "activados")}";
#if UNITY_EDITOR
        comprarMonedas.interactable = lista && !comprando;
        quitarAnuncios.interactable = lista && !comprando && !sinAnuncios;
#else
        comprarMonedas.interactable = false;
        quitarAnuncios.interactable = false;
#endif
    }
}
