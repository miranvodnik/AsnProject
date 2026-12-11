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
	// class associated with syntax rule accessor-declarations
	//

	[DataContract]
	public class	accessor_declarations : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule accessor-declarations
		public enum production_kind : ushort	// enumerated production(s) of syntax rule accessor-declarations
		{
			g_accessor_declarations_1 = 1,	// get-accessor-declaration set-accessor-declaration-optional

			g_accessor_declarations_2 = 2,	// set-accessor-declaration get-accessor-declaration-optional

		};
		#endregion
		#region production markers associated with the syntax rule accessor-declarations

		// markers associated with production: accessor-declarations -> get-accessor-declaration set-accessor-declaration-optional

		public enum production_marker_1 : ushort
		{
			m_get_accessor_declaration,
			m_set_accessor_declaration_optional,
			final
		};

		// markers associated with production: accessor-declarations -> set-accessor-declaration get-accessor-declaration-optional

		public enum production_marker_2 : ushort
		{
			m_set_accessor_declaration,
			m_get_accessor_declaration_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule accessor-declarations

		// Constructor declaration(s) associated with production(s) of syntax rule accessor-declarations

		//
		// Constructor associated with the following production(s)
		// accessor-declarations -> get-accessor-declaration set-accessor-declaration-optional

		//

		public accessor_declarations (get_accessor_declaration p_get_accessor_declaration, set_accessor_declaration_optional p_set_accessor_declaration_optional) : base ((uint) ProductionID._accessor_declarations_ID, (uint) production_kind.g_accessor_declarations_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_get_accessor_declaration = p_get_accessor_declaration;
			children[1] = m_set_accessor_declaration_optional = p_set_accessor_declaration_optional;
		}

		//
		// Constructor associated with the following production(s)
		// accessor-declarations -> set-accessor-declaration get-accessor-declaration-optional

		//

		public accessor_declarations (set_accessor_declaration p_set_accessor_declaration, get_accessor_declaration_optional p_get_accessor_declaration_optional) : base ((uint) ProductionID._accessor_declarations_ID, (uint) production_kind.g_accessor_declarations_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_set_accessor_declaration = p_set_accessor_declaration;
			children[1] = m_get_accessor_declaration_optional = p_get_accessor_declaration_optional;
		}

		public accessor_declarations () { }

		// Copy constructor

		public accessor_declarations (accessor_declarations p_accessor_declarations) : base (p_accessor_declarations.id, p_accessor_declarations.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_accessor_declarations.appInfo;
			switch ((production_kind) p_accessor_declarations.kind)
			{
				case production_kind.g_accessor_declarations_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_get_accessor_declaration = (p_accessor_declarations.m_get_accessor_declaration != null) ? new get_accessor_declaration (p_accessor_declarations.m_get_accessor_declaration) : null) != null) m_get_accessor_declaration.parent = this;
					if ((children [1] = m_set_accessor_declaration_optional = (p_accessor_declarations.m_set_accessor_declaration_optional != null) ? new set_accessor_declaration_optional (p_accessor_declarations.m_set_accessor_declaration_optional) : null) != null) m_set_accessor_declaration_optional.parent = this;
					break;
				case production_kind.g_accessor_declarations_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_set_accessor_declaration = (p_accessor_declarations.m_set_accessor_declaration != null) ? new set_accessor_declaration (p_accessor_declarations.m_set_accessor_declaration) : null) != null) m_set_accessor_declaration.parent = this;
					if ((children [1] = m_get_accessor_declaration_optional = (p_accessor_declarations.m_get_accessor_declaration_optional != null) ? new get_accessor_declaration_optional (p_accessor_declarations.m_get_accessor_declaration_optional) : null) != null) m_get_accessor_declaration_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "accessor_declarations" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new accessor_declarations (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_get_accessor_declaration?.Dispose ();
			m_set_accessor_declaration_optional?.Dispose ();
			m_set_accessor_declaration?.Dispose ();
			m_get_accessor_declaration_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule accessor-declarations

		// Content changing function(s) associated with production(s) of syntax rule accessor-declarations

		//
		// Content changing function associated with following production(s)
		// accessor-declarations -> get-accessor-declaration set-accessor-declaration-optional

		//

		public void change(get_accessor_declaration p_get_accessor_declaration, set_accessor_declaration_optional p_set_accessor_declaration_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_declarations_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_get_accessor_declaration = p_get_accessor_declaration;
			children [1] = m_set_accessor_declaration_optional = p_set_accessor_declaration_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// accessor-declarations -> set-accessor-declaration get-accessor-declaration-optional

		//

		public void change(set_accessor_declaration p_set_accessor_declaration, get_accessor_declaration_optional p_get_accessor_declaration_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_declarations_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_set_accessor_declaration = p_set_accessor_declaration;
			children [1] = m_get_accessor_declaration_optional = p_get_accessor_declaration_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule accessor-declarations
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_get_accessor_declaration != null) && m_get_accessor_declaration.checkInclusion (element) ||
				(m_set_accessor_declaration_optional != null) && m_set_accessor_declaration_optional.checkInclusion (element) ||
				(m_set_accessor_declaration != null) && m_set_accessor_declaration.checkInclusion (element) ||
				(m_get_accessor_declaration_optional != null) && m_get_accessor_declaration_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule accessor-declarations

		//
		// emit production tree node associated with any production of syntax rule accessor-declarations
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_accessor_declarations_1:
					// emit syntax tree node associated with production
					// accessor-declarations: get-accessor-declaration set-accessor-declaration-optional

					s += m_get_accessor_declaration.Emit (depth - 1);
					s += " ";
					s += m_set_accessor_declaration_optional.Emit (depth - 1);
				break;
				case production_kind.g_accessor_declarations_2:
					// emit syntax tree node associated with production
					// accessor-declarations: set-accessor-declaration get-accessor-declaration-optional

					s += m_set_accessor_declaration.Emit (depth - 1);
					s += " ";
					s += m_get_accessor_declaration_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule accessor-declarations
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "accessor_declarations (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_accessor_declarations_1:
					// emit syntax tree node associated with production
					// accessor-declarations: get-accessor-declaration set-accessor-declaration-optional

					s += m_get_accessor_declaration.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_set_accessor_declaration_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_accessor_declarations_2:
					// emit syntax tree node associated with production
					// accessor-declarations: set-accessor-declaration get-accessor-declaration-optional

					s += m_set_accessor_declaration.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_get_accessor_declaration_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule accessor-declarations

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-declarations with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			accessor_declarations.production_kind kind = (accessor_declarations.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case accessor_declarations.production_kind.g_accessor_declarations_1:
					// traverse syntax tree node associated with production
					// accessor-declarations: get-accessor-declaration set-accessor-declaration-optional

						m_get_accessor_declaration.Visit (visitor, appData);
						m_set_accessor_declaration_optional.Visit (visitor, appData);
				break;
				case accessor_declarations.production_kind.g_accessor_declarations_2:
					// traverse syntax tree node associated with production
					// accessor-declarations: set-accessor-declaration get-accessor-declaration-optional

						m_set_accessor_declaration.Visit (visitor, appData);
						m_get_accessor_declaration_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_get_accessor_declaration?.reparent (this);
			m_set_accessor_declaration_optional?.reparent (this);
			m_set_accessor_declaration?.reparent (this);
			m_get_accessor_declaration_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule accessor-declarations
		//

		public void _init ()
		{
			m_get_accessor_declaration = null;
			m_set_accessor_declaration_optional = null;
			m_set_accessor_declaration = null;
			m_get_accessor_declaration_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule accessor-declarations

		// counter of all nodes associated with syntax rule accessor-declarations
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule accessor-declarations
		[DataMember (Name = "m_get_accessor_declaration")] public get_accessor_declaration m_get_accessor_declaration { get; private set; }
		[DataMember (Name = "m_set_accessor_declaration_optional")] public set_accessor_declaration_optional m_set_accessor_declaration_optional { get; private set; }
		[DataMember (Name = "m_set_accessor_declaration")] public set_accessor_declaration m_set_accessor_declaration { get; private set; }
		[DataMember (Name = "m_get_accessor_declaration_optional")] public get_accessor_declaration_optional m_get_accessor_declaration_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule accessor-declarations

		// delegate function (callback) prototype associated with syntax rule accessor-declarations
		public delegate bool accessor_declarations_Callback (SyntaxTreeCallbackReason reason, accessor_declarations.production_kind kind, accessor_declarations p_accessor_declarations);

		// event associated with syntax rule accessor-declarations
		public event accessor_declarations_Callback accessor_declarations_Event;

		// event trigger associated with syntax rule accessor-declarations
		public bool Raise_accessor_declarations_Event (SyntaxTreeCallbackReason reason, accessor_declarations.production_kind kind, accessor_declarations p_accessor_declarations)
		{
			bool? status = accessor_declarations_Event?.Invoke (reason, kind, p_accessor_declarations);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule accessor-declarations
		//
		// traverse syntax tree node associated with any production of syntax rule accessor-declarations
		//

		public void Traverse (accessor_declarations p_accessor_declarations)
		{
			if (p_accessor_declarations.isLocked())
				return;
			p_accessor_declarations.dolock();
			accessor_declarations.production_kind kind = (accessor_declarations.production_kind) p_accessor_declarations.kind;
			p_accessor_declarations.turn_reset ();
			if (Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_accessor_declarations))
			switch (kind)
			{
				case accessor_declarations.production_kind.g_accessor_declarations_1:
					// traverse syntax tree node associated with production
					// accessor-declarations: get-accessor-declaration set-accessor-declaration-optional

					if (Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_declarations))
						Traverse (p_accessor_declarations.m_get_accessor_declaration);
					p_accessor_declarations.turn_inc ();
					if (Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_declarations))
						Traverse (p_accessor_declarations.m_set_accessor_declaration_optional);
					p_accessor_declarations.turn_inc ();
					Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_declarations);
				break;
				case accessor_declarations.production_kind.g_accessor_declarations_2:
					// traverse syntax tree node associated with production
					// accessor-declarations: set-accessor-declaration get-accessor-declaration-optional

					if (Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_declarations))
						Traverse (p_accessor_declarations.m_set_accessor_declaration);
					p_accessor_declarations.turn_inc ();
					if (Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_declarations))
						Traverse (p_accessor_declarations.m_get_accessor_declaration_optional);
					p_accessor_declarations.turn_inc ();
					Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_declarations);
				break;
			}
			Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_accessor_declarations);
			p_accessor_declarations.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-declarations
		//

		public void TraverseCommon (accessor_declarations p_accessor_declarations)
		{
			accessor_declarations.production_kind kind = (accessor_declarations.production_kind) p_accessor_declarations.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_accessor_declarations))
			switch (kind)
			{
				case accessor_declarations.production_kind.g_accessor_declarations_1:
					// traverse syntax tree node associated with production
					// accessor-declarations: get-accessor-declaration set-accessor-declaration-optional

						TraverseCommon (p_accessor_declarations.m_get_accessor_declaration);
						TraverseCommon (p_accessor_declarations.m_set_accessor_declaration_optional);
				break;
				case accessor_declarations.production_kind.g_accessor_declarations_2:
					// traverse syntax tree node associated with production
					// accessor-declarations: set-accessor-declaration get-accessor-declaration-optional

						TraverseCommon (p_accessor_declarations.m_set_accessor_declaration);
						TraverseCommon (p_accessor_declarations.m_get_accessor_declaration_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_accessor_declarations);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule accessor-declarations

		//
		// create syntax tree node associated with production
		// accessor-declarations: get-accessor-declaration set-accessor-declaration-optional

		//

		public accessor_declarations accessor_declarations_1 (get_accessor_declaration p_get_accessor_declaration, set_accessor_declaration_optional p_set_accessor_declaration_optional)
		{
			accessor_declarations p_accessor_declarations_ref = new accessor_declarations(p_get_accessor_declaration, p_set_accessor_declaration_optional);
			p_get_accessor_declaration.parent = p_accessor_declarations_ref;
			p_set_accessor_declaration_optional.parent = p_accessor_declarations_ref;
			Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_declarations.production_kind.g_accessor_declarations_1, p_accessor_declarations_ref);
			return p_accessor_declarations_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-declarations: set-accessor-declaration get-accessor-declaration-optional

		//

		public accessor_declarations accessor_declarations_2 (set_accessor_declaration p_set_accessor_declaration, get_accessor_declaration_optional p_get_accessor_declaration_optional)
		{
			accessor_declarations p_accessor_declarations_ref = new accessor_declarations(p_set_accessor_declaration, p_get_accessor_declaration_optional);
			p_set_accessor_declaration.parent = p_accessor_declarations_ref;
			p_get_accessor_declaration_optional.parent = p_accessor_declarations_ref;
			Raise_accessor_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_declarations.production_kind.g_accessor_declarations_2, p_accessor_declarations_ref);
			return p_accessor_declarations_ref;
		}
		#endregion
	};
}
