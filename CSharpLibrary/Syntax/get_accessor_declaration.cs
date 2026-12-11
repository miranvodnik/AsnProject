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
	// class associated with syntax rule get-accessor-declaration
	//

	[DataContract]
	public class	get_accessor_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule get-accessor-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule get-accessor-declaration
		{
			g_get_accessor_declaration_1 = 1,	// attributes-optional accessor-modifier-optional get accessor-body

		};
		#endregion
		#region production markers associated with the syntax rule get-accessor-declaration

		// markers associated with production: get-accessor-declaration -> attributes-optional accessor-modifier-optional get accessor-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_accessor_modifier_optional,
			m_accessor_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule get-accessor-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule get-accessor-declaration

		//
		// Constructor associated with the following production(s)
		// get-accessor-declaration -> attributes-optional accessor-modifier-optional get accessor-body

		//

		public get_accessor_declaration (attributes_optional p_attributes_optional, accessor_modifier_optional p_accessor_modifier_optional, SyntaxTreeToken p_token, accessor_body p_accessor_body) : base ((uint) ProductionID._get_accessor_declaration_ID, (uint) production_kind.g_get_accessor_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_accessor_modifier_optional = p_accessor_modifier_optional;
			children[2] = m_get = p_token;
			children[3] = m_accessor_body = p_accessor_body;
		}

		public get_accessor_declaration () { }

		// Copy constructor

		public get_accessor_declaration (get_accessor_declaration p_get_accessor_declaration) : base (p_get_accessor_declaration.id, p_get_accessor_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_get_accessor_declaration.appInfo;
			switch ((production_kind) p_get_accessor_declaration.kind)
			{
				case production_kind.g_get_accessor_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_attributes_optional = (p_get_accessor_declaration.m_attributes_optional != null) ? new attributes_optional (p_get_accessor_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_accessor_modifier_optional = (p_get_accessor_declaration.m_accessor_modifier_optional != null) ? new accessor_modifier_optional (p_get_accessor_declaration.m_accessor_modifier_optional) : null) != null) m_accessor_modifier_optional.parent = this;
					if ((children [2] = m_get = (p_get_accessor_declaration.m_get != null) ? new SyntaxTreeToken (p_get_accessor_declaration.m_get) : null) != null) m_get.parent = this;
					if ((children [3] = m_accessor_body = (p_get_accessor_declaration.m_accessor_body != null) ? new accessor_body (p_get_accessor_declaration.m_accessor_body) : null) != null) m_accessor_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "get_accessor_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new get_accessor_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_accessor_modifier_optional?.Dispose ();
			m_get?.Dispose ();
			m_accessor_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule get-accessor-declaration

		// Content changing function(s) associated with production(s) of syntax rule get-accessor-declaration

		//
		// Content changing function associated with following production(s)
		// get-accessor-declaration -> attributes-optional accessor-modifier-optional get accessor-body

		//

		public void change(attributes_optional p_attributes_optional, accessor_modifier_optional p_accessor_modifier_optional, SyntaxTreeToken p_token, accessor_body p_accessor_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_get_accessor_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_accessor_modifier_optional = p_accessor_modifier_optional;
			children [2] = m_get = p_token;
			children [3] = m_accessor_body = p_accessor_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule get-accessor-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_accessor_modifier_optional != null) && m_accessor_modifier_optional.checkInclusion (element) ||
				(m_get != null) && m_get.checkInclusion (element) ||
				(m_accessor_body != null) && m_accessor_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule get-accessor-declaration

		//
		// emit production tree node associated with any production of syntax rule get-accessor-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_get_accessor_declaration_1:
					// emit syntax tree node associated with production
					// get-accessor-declaration: attributes-optional accessor-modifier-optional get accessor-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_accessor_modifier_optional.Emit (depth - 1);
					s += " ";
					s += m_get.Emit (depth - 1);
					s += " ";
					s += m_accessor_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule get-accessor-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "get_accessor_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_get_accessor_declaration_1:
					// emit syntax tree node associated with production
					// get-accessor-declaration: attributes-optional accessor-modifier-optional get accessor-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_accessor_modifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "get";
					s += ' ';
					s += m_accessor_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule get-accessor-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule get-accessor-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			get_accessor_declaration.production_kind kind = (get_accessor_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case get_accessor_declaration.production_kind.g_get_accessor_declaration_1:
					// traverse syntax tree node associated with production
					// get-accessor-declaration: attributes-optional accessor-modifier-optional get accessor-body

						m_attributes_optional.Visit (visitor, appData);
						m_accessor_modifier_optional.Visit (visitor, appData);
						m_get.Visit (visitor, appData);
						m_accessor_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_accessor_modifier_optional?.reparent (this);
			m_get?.reparent (this);
			m_accessor_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule get-accessor-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_accessor_modifier_optional = null;
			m_get = null;
			m_accessor_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule get-accessor-declaration

		// counter of all nodes associated with syntax rule get-accessor-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule get-accessor-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_accessor_modifier_optional")] public accessor_modifier_optional m_accessor_modifier_optional { get; private set; }
		[DataMember (Name = "m_get")] public SyntaxTreeToken m_get { get; private set; }
		[DataMember (Name = "m_accessor_body")] public accessor_body m_accessor_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule get-accessor-declaration

		// delegate function (callback) prototype associated with syntax rule get-accessor-declaration
		public delegate bool get_accessor_declaration_Callback (SyntaxTreeCallbackReason reason, get_accessor_declaration.production_kind kind, get_accessor_declaration p_get_accessor_declaration);

		// event associated with syntax rule get-accessor-declaration
		public event get_accessor_declaration_Callback get_accessor_declaration_Event;

		// event trigger associated with syntax rule get-accessor-declaration
		public bool Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason reason, get_accessor_declaration.production_kind kind, get_accessor_declaration p_get_accessor_declaration)
		{
			bool? status = get_accessor_declaration_Event?.Invoke (reason, kind, p_get_accessor_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule get-accessor-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule get-accessor-declaration
		//

		public void Traverse (get_accessor_declaration p_get_accessor_declaration)
		{
			if (p_get_accessor_declaration.isLocked())
				return;
			p_get_accessor_declaration.dolock();
			get_accessor_declaration.production_kind kind = (get_accessor_declaration.production_kind) p_get_accessor_declaration.kind;
			p_get_accessor_declaration.turn_reset ();
			if (Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_get_accessor_declaration))
			switch (kind)
			{
				case get_accessor_declaration.production_kind.g_get_accessor_declaration_1:
					// traverse syntax tree node associated with production
					// get-accessor-declaration: attributes-optional accessor-modifier-optional get accessor-body

					if (Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_get_accessor_declaration))
						Traverse (p_get_accessor_declaration.m_attributes_optional);
					p_get_accessor_declaration.turn_inc ();
					if (Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_get_accessor_declaration))
						Traverse (p_get_accessor_declaration.m_accessor_modifier_optional);
					p_get_accessor_declaration.turn_inc ();
					if (Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_get_accessor_declaration))
						Traverse (p_get_accessor_declaration.m_accessor_body);
					p_get_accessor_declaration.turn_inc ();
					Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_get_accessor_declaration);
				break;
			}
			Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_get_accessor_declaration);
			p_get_accessor_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule get-accessor-declaration
		//

		public void TraverseCommon (get_accessor_declaration p_get_accessor_declaration)
		{
			get_accessor_declaration.production_kind kind = (get_accessor_declaration.production_kind) p_get_accessor_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_get_accessor_declaration))
			switch (kind)
			{
				case get_accessor_declaration.production_kind.g_get_accessor_declaration_1:
					// traverse syntax tree node associated with production
					// get-accessor-declaration: attributes-optional accessor-modifier-optional get accessor-body

						TraverseCommon (p_get_accessor_declaration.m_attributes_optional);
						TraverseCommon (p_get_accessor_declaration.m_accessor_modifier_optional);
						TraverseCommon (p_get_accessor_declaration.m_get);
						TraverseCommon (p_get_accessor_declaration.m_accessor_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_get_accessor_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule get-accessor-declaration

		//
		// create syntax tree node associated with production
		// get-accessor-declaration: attributes-optional accessor-modifier-optional get accessor-body

		//

		public get_accessor_declaration get_accessor_declaration_1 (attributes_optional p_attributes_optional, accessor_modifier_optional p_accessor_modifier_optional, SyntaxTreeToken p_token, accessor_body p_accessor_body)
		{
			get_accessor_declaration p_get_accessor_declaration_ref = new get_accessor_declaration(p_attributes_optional, p_accessor_modifier_optional, p_token, p_accessor_body);
			p_attributes_optional.parent = p_get_accessor_declaration_ref;
			p_accessor_modifier_optional.parent = p_get_accessor_declaration_ref;
			p_token.parent = p_get_accessor_declaration_ref;
			p_accessor_body.parent = p_get_accessor_declaration_ref;
			Raise_get_accessor_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, get_accessor_declaration.production_kind.g_get_accessor_declaration_1, p_get_accessor_declaration_ref);
			return p_get_accessor_declaration_ref;
		}
		#endregion
	};
}
