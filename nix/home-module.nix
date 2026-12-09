self:
{
  config,
  lib,
  pkgs,
  ...
}:

let
  cfg = config.programs.zerostrap;
  desktopEntry = "io.github.KloBraticc.Zerostrap.desktop";
  schemes = [
    "x-scheme-handler/roblox"
    "x-scheme-handler/roblox-player"
    "x-scheme-handler/roblox-studio"
    "x-scheme-handler/roblox-studio-auth"
    "x-scheme-handler/zerostrap"
  ];
in
{
  options.programs.zerostrap = {
    enable = lib.mkEnableOption "Zerostrap, a Roblox bootstrapper that launches Roblox through Sober";

    package = lib.mkOption {
      type = lib.types.package;
      default = self.packages.${pkgs.stdenv.hostPlatform.system}.zerostrap;
      defaultText = lib.literalExpression "zerostrap.packages.\${pkgs.stdenv.hostPlatform.system}.zerostrap";
      description = "The Zerostrap package to install.";
    };

    openRobloxLinks = lib.mkOption {
      type = lib.types.bool;
      default = false;
      description = "Open roblox:// and zerostrap:// links from the browser with Zerostrap through a Home Manager managed mimeapps.list. Zerostrap registers these links itself when this is off.";
    };
  };

  config = lib.mkIf cfg.enable {
    home.packages = [ cfg.package ];

    xdg.mimeApps = lib.mkIf cfg.openRobloxLinks {
      enable = lib.mkDefault true;
      defaultApplications = lib.genAttrs schemes (_: desktopEntry);
    };
  };
}
