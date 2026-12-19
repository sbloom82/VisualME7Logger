# Makefile for VisualME7Logger
# Requires: bash (Cygwin/MSYS/Git Bash) and dotnet
CONFIG ?= Debug

# NEVER export VERSION: the SDK will use it (incorrectly) as a version expected to be sanitized to 1.2.3.4
FULL_VERSION ?= $(shell git describe --tags --abbrev=4 --always --dirty)

NET_TFM := $(shell sed -n 's/.*<NetTfm>\([^<]*\)<\/NetTfm>.*/\1/p' Directory.Build.props | head -1)
ifeq ($(strip $(NET_TFM)),)
$(error Could not read NetTfm from Directory.Build.props)
endif
DOTNET_MAJOR := $(shell echo "$(NET_TFM)" | sed -n 's/^net\([0-9][0-9]*\).*/\1/p')

DEBUG_DIR := VisualME7Logger/bin/Debug
RELEASE_DIR := VisualME7Logger/bin/Release
INSTALLER := Installer/bin/Release/VisualME7Logger-$(FULL_VERSION).msi
PUBLISH_DIR := publish/VisualME7Logger

.PHONY: all debug release clean installer publish help force

all: debug

debug $(DEBUG_DIR)/VisualME7Logger.exe: force
	@$(MAKE) CONFIG=Debug build

release $(RELEASE_DIR)/VisualME7Logger.exe: force
	@$(MAKE) CONFIG=Release build

build:
	@echo "Building with dotnet ($(CONFIG), $(FULL_VERSION))..."
	@FULL_VERSION=$(FULL_VERSION) dotnet build VisualME7Logger.sln --configuration $(CONFIG) --verbosity minimal

publish:
	@echo "Publishing to $(PUBLISH_DIR) ($(FULL_VERSION))..."
	@rm -rf "$(PUBLISH_DIR)"
	@FULL_VERSION=$(FULL_VERSION) dotnet publish VisualME7Logger/VisualME7Logger.csproj --configuration Release --self-contained false -p:PublishSingleFile=false -o $(PUBLISH_DIR) --verbosity minimal
	@FULL_VERSION=$(FULL_VERSION) dotnet publish LDRPIDTool/LDRPIDTool.csproj --configuration Release --self-contained false -p:PublishSingleFile=false -o $(PUBLISH_DIR) --verbosity minimal
	@test -f "$(PUBLISH_DIR)/VisualME7Logger.exe" || { echo "error: VisualME7Logger.exe missing from $(PUBLISH_DIR)"; exit 1; }
	@test -f "$(PUBLISH_DIR)/LDRPIDTool.exe" || { echo "error: LDRPIDTool.exe missing from $(PUBLISH_DIR)"; exit 1; }
	@test -f "$(PUBLISH_DIR)/ME7Check.exe" || { echo "error: ME7Check.exe missing from $(PUBLISH_DIR)"; exit 1; }
	@test -f "$(PUBLISH_DIR)/me7_95040.exe" || { echo "error: me7_95040.exe missing from $(PUBLISH_DIR)"; exit 1; }
	@test ! -f "$(PUBLISH_DIR)/ME7Logger.exe" || { echo "error: ME7Logger.exe must not be shipped"; exit 1; }

installer $(INSTALLER): publish Installer/Product.wxs Makefile Directory.Build.props .config/dotnet-tools.json Installer/installer.ps1
	@echo "Building $(INSTALLER) ($(FULL_VERSION), $(NET_TFM))..."
	@FULL_VERSION=$(FULL_VERSION) DOTNET_MAJOR=$(DOTNET_MAJOR) PublishDir="$(PUBLISH_DIR)/" \
	powershell.exe -NoProfile -ExecutionPolicy Bypass -File Installer/installer.ps1

clean:
	@echo "Cleaning build artifacts..."
	@find . -type d \( -name "bin" -o -name "obj" \) -exec rm -rf {} + 2>/dev/null || true
	@rm -rf publish

help:
	@echo "Available targets:"
	@echo "  make debug     - Build in Debug configuration (default)"
	@echo "  make release   - Build in Release configuration"
	@echo "  make publish   - Framework-dependent publish folder (not MSI)"
	@echo "  make installer - Build the MSI installer"
	@echo "  make clean     - Remove all build artifacts"
	@echo "  make help      - Show this help message"
