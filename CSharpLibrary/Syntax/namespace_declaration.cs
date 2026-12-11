//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule namespace-declaration
	//

	[DataContract]
	public class	namespace_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule namespace-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule namespace-declaration
		{
			g_namespace_declaration_1 = 1,	// namespace qualified-identifier namespace-body semicolon-sign-optional

		};
		#endregion
		#region production markers associated with the syntax rule namespace-declaration

		// markers associated with production: namespace-declaration -> namespace qualified-identifier namespace-body semicolon-sign-optional

		public enum production_marker_1 : ushort
		{
			m_qualified_identifier,
			m_namespace_body,
			m_semicolon_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule namespace-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule namespace-declaration

		//
		// Constructor associated with the following production(s)
		// namespace-declaration -> namespace qualified-identifier namespace-body semicolon-sign-optional

		//

		public namespace_declaration (SyntaxTreeToken p_token, qualified_identifier p_qualified_identifier, namespace_body p_namespace_body, semicolon_sign_optional p_semicolon_sign_optional) : base ((uint) ProductionID._namespace_declaration_ID, (uint) production_kind.g_namespace_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_namespace = p_token;
			children[1] = m_qualified_identifier = p_qualified_identifier;
			children[2] = m_namespace_body = p_namespace_body;
			children[3] = m_semicolon_sign_optional = p_semicolon_sign_optional;
		}

		public namespace_declaration () { }

		// Copy constructor

		public namespace_declaration (namespace_declaration p_namespace_declaration) : base (p_namespace_declaration.id, p_namespace_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_namespace_declaration.appInfo;
			switch ((production_kind) p_namespace_declaration.kind)
			{
				case production_kind.g_namespace_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_namespace = (p_namespace_declaration.m_namespace != null) ? new SyntaxTreeToken (p_namespace_declaration.m_namespace) : null) != null) m_namespace.parent = this;
					if ((children [1] = m_qualified_identifier = (p_namespace_declaration.m_qualified_identifier != null) ? new qualified_identifier (p_namespace_declaration.m_qualified_identifier) : null) != null) m_qualified_identifier.parent = this;
					if ((children [2] = m_namespace_body = (p_namespace_declaration.m_namespace_body != null) ? new namespace_body (p_namespace_declaration.m_namespace_body) : null) != null) m_namespace_body.parent = this;
					if ((children [3] = m_semicolon_sign_optional = (p_namespace_declaration.m_semicolon_sign_optional != null) ? new semicolon_sign_optional (p_namespace_declaration.m_semicolon_sign_optional) : null) != null) m_semicolon_sign_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "namespace_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new namespace_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_namespace?.Dispose ();
			m_qualified_identifier?.Dispose ();
			m_namespace_body?.Dispose ();
			m_semicolon_sign_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule namespace-declaration

		// Content changing function(s) associated with production(s) of syntax rule namespace-declaration

		//
		// Content changing function associated with following production(s)
		// namespace-declaration -> namespace qualified-identifier namespace-body semicolon-sign-optional

		//

		public void change(SyntaxTreeToken p_token, qualified_identifier p_qualified_identifier, namespace_body p_namespace_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_namespace = p_token;
			children [1] = m_qualified_identifier = p_qualified_identifier;
			children [2] = m_namespace_body = p_namespace_body;
			children [3] = m_semicolon_sign_optional = p_semicolon_sign_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule namespace-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_namespace != null) && m_namespace.checkInclusion (element) ||
				(m_qualified_identifier != null) && m_qualified_identifier.checkInclusion (element) ||
				(m_namespace_body != null) && m_namespace_body.checkInclusion (element) ||
				(m_semicolon_sign_optional != null) && m_semicolon_sign_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule namespace-declaration

		//
		// emit production tree node associated with any production of syntax rule namespace-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_namespace_declaration_1:
					// emit syntax tree node associated with production
					// namespace-declaration: namespace qualified-identifier namespace-body semicolon-sign-optional

					s += m_namespace.Emit (depth - 1);
					s += " ";
					s += m_qualified_identifier.Emit (depth - 1);
					s += " ";
					s += m_namespace_body.Emit (depth - 1);
					s += " ";
					s += m_semicolon_sign_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule namespace-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "namespace_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_namespace_declaration_1:
					// emit syntax tree node associated with production
					// namespace-declaration: namespace qualified-identifier namespace-body semicolon-sign-optional

					s += "namespace";
					s += ' ';
					s += m_qualified_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_namespace_body.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_semicolon_sign_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule namespace-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			namespace_declaration.production_kind kind = (namespace_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case namespace_declaration.production_kind.g_namespace_declaration_1:
					// traverse syntax tree node associated with production
					// namespace-declaration: namespace qualified-identifier namespace-body semicolon-sign-optional

						m_namespace.Visit (visitor, appData);
						m_qualified_identifier.Visit (visitor, appData);
						m_namespace_body.Visit (visitor, appData);
						m_semicolon_sign_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_namespace?.reparent (this);
			m_qualified_identifier?.reparent (this);
			m_namespace_body?.reparent (this);
			m_semicolon_sign_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule namespace-declaration
		//

		public void _init ()
		{
			m_namespace = null;
			m_qualified_identifier = null;
			m_namespace_body = null;
			m_semicolon_sign_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule namespace-declaration

		// counter of all nodes associated with syntax rule namespace-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule namespace-declaration
		[DataMember (Name = "m_namespace")] public SyntaxTreeToken m_namespace { get; private set; }
		[DataMember (Name = "m_qualified_identifier")] public qualified_identifier m_qualified_identifier { get; private set; }
		[DataMember (Name = "m_namespace_body")] public namespace_body m_namespace_body { get; private set; }
		[DataMember (Name = "m_semicolon_sign_optional")] public semicolon_sign_optional m_semicolon_sign_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule namespace-declaration

		// delegate function (callback) prototype associated with syntax rule namespace-declaration
		public delegate bool namespace_declaration_Callback (SyntaxTreeCallbackReason reason, namespace_declaration.production_kind kind, namespace_declaration p_namespace_declaration);

		// event associated with syntax rule namespace-declaration
		public event namespace_declaration_Callback namespace_declaration_Event;

		// event trigger associated with syntax rule namespace-declaration
		public bool Raise_namespace_declaration_Event (SyntaxTreeCallbackReason reason, namespace_declaration.production_kind kind, namespace_declaration p_namespace_declaration)
		{
			bool? status = namespace_declaration_Event?.Invoke (reason, kind, p_namespace_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule namespace-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule namespace-declaration
		//

		public void Traverse (namespace_declaration p_namespace_declaration)
		{
			if (p_namespace_declaration.isLocked())
				return;
			p_namespace_declaration.dolock();
			namespace_declaration.production_kind kind = (namespace_declaration.production_kind) p_namespace_declaration.kind;
			p_namespace_declaration.turn_reset ();
			if (Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_namespace_declaration))
			switch (kind)
			{
				case namespace_declaration.production_kind.g_namespace_declaration_1:
					// traverse syntax tree node associated with production
					// namespace-declaration: namespace qualified-identifier namespace-body semicolon-sign-optional

					if (Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_declaration))
						Traverse (p_namespace_declaration.m_qualified_identifier);
					p_namespace_declaration.turn_inc ();
					if (Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_declaration))
						Traverse (p_namespace_declaration.m_namespace_body);
					p_namespace_declaration.turn_inc ();
					if (Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_declaration))
						Traverse (p_namespace_declaration.m_semicolon_sign_optional);
					p_namespace_declaration.turn_inc ();
					Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_declaration);
				break;
			}
			Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_namespace_declaration);
			p_namespace_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-declaration
		//

		public void TraverseCommon (namespace_declaration p_namespace_declaration)
		{
			namespace_declaration.production_kind kind = (namespace_declaration.production_kind) p_namespace_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_namespace_declaration))
			switch (kind)
			{
				case namespace_declaration.production_kind.g_namespace_declaration_1:
					// traverse syntax tree node associated with production
					// namespace-declaration: namespace qualified-identifier namespace-body semicolon-sign-optional

						TraverseCommon (p_namespace_declaration.m_namespace);
						TraverseCommon (p_namespace_declaration.m_qualified_identifier);
						TraverseCommon (p_namespace_declaration.m_namespace_body);
						TraverseCommon (p_namespace_declaration.m_semicolon_sign_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_namespace_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule namespace-declaration

		//
		// create syntax tree node associated with production
		// namespace-declaration: namespace qualified-identifier namespace-body semicolon-sign-optional

		//

		public namespace_declaration namespace_declaration_1 (SyntaxTreeToken p_token, qualified_identifier p_qualified_identifier, namespace_body p_namespace_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			namespace_declaration p_namespace_declaration_ref = new namespace_declaration(p_token, p_qualified_identifier, p_namespace_body, p_semicolon_sign_optional);
			p_token.parent = p_namespace_declaration_ref;
			p_qualified_identifier.parent = p_namespace_declaration_ref;
			p_namespace_body.parent = p_namespace_declaration_ref;
			p_semicolon_sign_optional.parent = p_namespace_declaration_ref;
			Raise_namespace_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_declaration.production_kind.g_namespace_declaration_1, p_namespace_declaration_ref);
			return p_namespace_declaration_ref;
		}
		#endregion
	};
}
