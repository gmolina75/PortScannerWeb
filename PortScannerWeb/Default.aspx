<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PortScannerWeb.Default" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Escáner de Puertos</title>
    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <style>
        .result-label {
            font-weight: bold;
            padding: 0.5rem;
            border-radius: 0.375rem;
        }
        .open { background-color: #d4edda; color: #155724; }
        .closed { background-color: #f8d7da; color: #721c24; }
        .error { background-color: #fff3cd; color: #856404; }
        .public-ip-box {
            background: #f8f9fa;
            border: 1px solid #dee2e6;
            border-radius: 0.375rem;
            padding: 1rem;
            margin-bottom: 1.5rem;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class="container mt-3">
        <div class="row">
            <div class="col-md-12">
                <div class="public-ip-box">
                    <h5><i class="fas fa-globe me-2"></i>Tu dirección IP pública:</h5>
                    <p id="publicIP" class="mb-0 fs-5 fw-bold">Detectando...</p>
                    <button id="btnUseMyIP" class="btn btn-sm btn-outline-primary mt-2" disabled>
                        <i class="fas fa-arrow-right me-1"></i>Usar esta IP
                    </button>
                </div>
            </div>
        </div>
    </div>

    <form id="form1" runat="server">
        <div class="container mt-3">
            <div class="row justify-content-center">
                <div class="col-md-6">
                    <div class="card shadow">
                        <div class="card-header bg-primary text-white">
                            <h4 class="mb-0"><i class="fas fa-network-wired me-2"></i>Verificador de Puertos</h4>
                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label for="txtIP" class="form-label">Dirección IP o Dominio</label>
                                <input type="text" class="form-control" id="txtIP" runat="server" placeholder="Ej: 192.168.1.1 o google.com" />
                            </div>
                            <div class="mb-3">
                                <label for="txtPort" class="form-label">Puerto (1-65535)</label>
                                <input type="number" class="form-control" id="txtPort" runat="server" min="1" max="65535" placeholder="Ej: 80" />
                            </div>
                            <div class="form-check mb-3">
                                <input class="form-check-input" type="checkbox" id="chkCommon" runat="server" />
                                <label class="form-check-label" for="chkCommon">Escanear puertos comunes (80, 443, 22, 3389)</label>
                            </div>
                            <div class="d-grid gap-2 d-md-flex justify-content-md-end">
                                <asp:Button ID="btnClear" runat="server" Text="Limpiar" CssClass="btn btn-secondary me-md-2" OnClick="btnClear_Click" />
                                <asp:Button ID="btnScan" runat="server" Text="Verificar Puerto" CssClass="btn btn-primary" OnClick="btnScan_Click" />
                            </div>
                        </div>
                        <div class="card-footer">
                            <asp:Label ID="lblResult" runat="server" CssClass="result-label d-none" EnableViewState="false"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <!-- jQuery y Bootstrap JS -->
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <!-- Script para obtener IP pública -->
    <script>
        $(document).ready(function () {
            $.getJSON('https://api.ipify.org?format=json')
                .done(function (data) {
                    $('#publicIP').text(data.ip);
                    $('#btnUseMyIP').prop('disabled', false).click(function () {
                        $('#txtIP').val(data.ip);
                    });
                })
                .fail(function () {
                    $('#publicIP').text('No disponible');
                    $('#btnUseMyIP').prop('disabled', true);
                });
        });
    </script>
</body>
</html>