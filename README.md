# VR作品「ハサミとロボット」

Unityで制作した、ハサミとロボットアームの動きと効果音を組み合わせたVR作品です。ハサミが先に開閉し、少し間をおいてアームの関節が動きます。

![VR空間で黄色い手がハサミを持ち、ロボットアームと植物が見える場面](docs/images/vr-scissors-scene.jpg)

*ハサミとロボットアームが登場するVR作品の画面です。*

## 動作の流れ

```mermaid
flowchart TD
    A[キーボードの A キー] --> B[ハサミが閉じ、効果音を鳴らす]
    B --> C[ハサミが開く]
    A --> D[5 秒待つ]
    D --> E[アームの関節を回し、効果音を鳴らす]
    E --> F[1.5 秒後に元の姿勢へ戻り、効果音を鳴らす]
```

図の待ち時間は `SampleScene` の設定値です。ハサミとアームの動作は同じ入力からそれぞれ始まります。

## 担当範囲

- ハサミとロボットアームの動作実装（Unity / C#）
- 効果音・環境音の実装
- ハサミ・土・部屋の3Dモデリング（Blender）

## Unityで開く

1. このリポジトリをクローンし、Unity Hubでリポジトリのルートを開きます。
2. [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) に記載の Unity `2022.3.62f3` を使用します。
3. Project ウィンドウの `Assets/Scenes/SampleScene.unity` を開きます。

XR設定には Oculus XR Plugin を使用しています。動作スクリプトの起点はキーボードの `A` キーです。

## 主なファイル

| ファイル | 内容 |
| --- | --- |
| [SampleScene.unity](Assets/Scenes/SampleScene.unity) | モデル、動作の設定、音源を配置したUnityシーン |
| [RobotScissors.cs](Assets/RobotScissors.cs) | 入力、ハサミとアームの角度、効果音を制御するC#スクリプト |
| [ハサミ.fbx](Assets/ハサミ.fbx)・[ロボットのアーム.fbx](Assets/ロボットのアーム.fbx) | 3Dモデル |
| [腕を動かす音.mp3](Assets/腕を動かす音.mp3) | アームの効果音 |

## 作者

安田優斗
