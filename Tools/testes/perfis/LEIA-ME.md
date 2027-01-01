# Perfis de exemplo

Crianças inventadas, no formato que as versões anteriores do jogo gravavam no aparelho. Antes de cada
compilação, `Assets/_Project/Scripts/Editor/ConferirPerfis.cs` converte todos e para tudo se algum perder
estrela, amigo, semente, medalha ou passo.

Estes 7 foram montados à mão, campo por campo, a partir do código da versão de 21/12/2026. Assim que o
endereço de teste abrir com essa versão, troque-os por perfis jogados de verdade, sempre com apelido
inventado, nunca de criança real.

## Como copiar um perfil

**No Editor do Unity:** o menu Alfabicho → Criar perfil de A a Z cria o perfil e escreve o texto dele no
Console. Só serve de exemplo perfil de versão anterior (`versaoTrilha` menor que a de hoje). Para outro perfil, o texto fica em `PlayerPrefs.GetString("crianca_" + id)`.

**No navegador:** o jogo guarda os perfis no próprio navegador (IndexedDB). Com o jogo aberto, cole no
console do navegador a linha abaixo e procure `crianca_` no texto que aparecer. Ela ainda não foi testada:
conferir assim que o endereço de teste abrir.

```js
indexedDB.open('/idbfs').onsuccess = e => e.target.result.transaction('FILE_DATA').objectStore('FILE_DATA').openCursor().onsuccess = c => { const k = c.target.result; if (!k) return; if (/PlayerPrefs$/.test(k.key)) console.log(new TextDecoder().decode(k.value.contents)); k.continue(); };
```
