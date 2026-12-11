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
	// class associated with syntax rule event-accessor-declarations
	//

	[DataContract]
	public class	event_accessor_declarations : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule event-accessor-declarations
		public enum production_kind : ushort	// enumerated production(s) of syntax rule event-accessor-declarations
		{
			g_event_accessor_declarations_1 = 1,	// add-accessor-declaration remove-accessor-declaration

			g_event_accessor_declarations_2 = 2,	// remove-accessor-declaration add-accessor-declaration

		};
		#endregion
		#region production markers associated with the syntax rule event-accessor-declarations

		// markers associated with production: event-accessor-declarations -> add-accessor-declaration remove-accessor-declaration

		public enum production_marker_1 : ushort
		{
			m_add_accessor_declaration,
			m_remove_accessor_declaration,
			final
		};

		// markers associated with production: event-accessor-declarations -> remove-accessor-declaration add-accessor-declaration

		public enum production_marker_2 : ushort
		{
			m_remove_accessor_declaration,
			m_add_accessor_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule event-accessor-declarations

		// Constructor declaration(s) associated with production(s) of syntax rule event-accessor-declarations

		//
		// Constructor associated with the following production(s)
		// event-accessor-declarations -> add-accessor-declaration remove-accessor-declaration

		//

		public event_accessor_declarations (add_accessor_declaration p_add_accessor_declaration, remove_accessor_declaration p_remove_accessor_declaration) : base ((uint) ProductionID._event_accessor_declarations_ID, (uint) production_kind.g_event_accessor_declarations_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_add_accessor_declaration = p_add_accessor_declaration;
			children[1] = m_remove_accessor_declaration = p_remove_accessor_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// event-accessor-declarations -> remove-accessor-declaration add-accessor-declaration

		//

		public event_accessor_declarations (remove_accessor_declaration p_remove_accessor_declaration, add_accessor_declaration p_add_accessor_declaration) : base ((uint) ProductionID._event_accessor_declarations_ID, (uint) production_kind.g_event_accessor_declarations_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_remove_accessor_declaration = p_remove_accessor_declaration;
			children[1] = m_add_accessor_declaration = p_add_accessor_declaration;
		}

		public event_accessor_declarations () { }

		// Copy constructor

		public event_accessor_declarations (event_accessor_declarations p_event_accessor_declarations) : base (p_event_accessor_declarations.id, p_event_accessor_declarations.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_event_accessor_declarations.appInfo;
			switch ((production_kind) p_event_accessor_declarations.kind)
			{
				case production_kind.g_event_accessor_declarations_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_add_accessor_declaration = (p_event_accessor_declarations.m_add_accessor_declaration != null) ? new add_accessor_declaration (p_event_accessor_declarations.m_add_accessor_declaration) : null) != null) m_add_accessor_declaration.parent = this;
					if ((children [1] = m_remove_accessor_declaration = (p_event_accessor_declarations.m_remove_accessor_declaration != null) ? new remove_accessor_declaration (p_event_accessor_declarations.m_remove_accessor_declaration) : null) != null) m_remove_accessor_declaration.parent = this;
					break;
				case production_kind.g_event_accessor_declarations_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_remove_accessor_declaration = (p_event_accessor_declarations.m_remove_accessor_declaration != null) ? new remove_accessor_declaration (p_event_accessor_declarations.m_remove_accessor_declaration) : null) != null) m_remove_accessor_declaration.parent = this;
					if ((children [1] = m_add_accessor_declaration = (p_event_accessor_declarations.m_add_accessor_declaration != null) ? new add_accessor_declaration (p_event_accessor_declarations.m_add_accessor_declaration) : null) != null) m_add_accessor_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "event_accessor_declarations" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new event_accessor_declarations (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_add_accessor_declaration?.Dispose ();
			m_remove_accessor_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule event-accessor-declarations

		// Content changing function(s) associated with production(s) of syntax rule event-accessor-declarations

		//
		// Content changing function associated with following production(s)
		// event-accessor-declarations -> add-accessor-declaration remove-accessor-declaration

		//

		public void change(add_accessor_declaration p_add_accessor_declaration, remove_accessor_declaration p_remove_accessor_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_accessor_declarations_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_add_accessor_declaration = p_add_accessor_declaration;
			children [1] = m_remove_accessor_declaration = p_remove_accessor_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// event-accessor-declarations -> remove-accessor-declaration add-accessor-declaration

		//

		public void change(remove_accessor_declaration p_remove_accessor_declaration, add_accessor_declaration p_add_accessor_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_accessor_declarations_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_remove_accessor_declaration = p_remove_accessor_declaration;
			children [1] = m_add_accessor_declaration = p_add_accessor_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule event-accessor-declarations
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_add_accessor_declaration != null) && m_add_accessor_declaration.checkInclusion (element) ||
				(m_remove_accessor_declaration != null) && m_remove_accessor_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule event-accessor-declarations

		//
		// emit production tree node associated with any production of syntax rule event-accessor-declarations
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_event_accessor_declarations_1:
					// emit syntax tree node associated with production
					// event-accessor-declarations: add-accessor-declaration remove-accessor-declaration

					s += m_add_accessor_declaration.Emit (depth - 1);
					s += " ";
					s += m_remove_accessor_declaration.Emit (depth - 1);
				break;
				case production_kind.g_event_accessor_declarations_2:
					// emit syntax tree node associated with production
					// event-accessor-declarations: remove-accessor-declaration add-accessor-declaration

					s += m_remove_accessor_declaration.Emit (depth - 1);
					s += " ";
					s += m_add_accessor_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule event-accessor-declarations
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "event_accessor_declarations (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_event_accessor_declarations_1:
					// emit syntax tree node associated with production
					// event-accessor-declarations: add-accessor-declaration remove-accessor-declaration

					s += m_add_accessor_declaration.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_remove_accessor_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_event_accessor_declarations_2:
					// emit syntax tree node associated with production
					// event-accessor-declarations: remove-accessor-declaration add-accessor-declaration

					s += m_remove_accessor_declaration.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_add_accessor_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule event-accessor-declarations

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule event-accessor-declarations with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			event_accessor_declarations.production_kind kind = (event_accessor_declarations.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case event_accessor_declarations.production_kind.g_event_accessor_declarations_1:
					// traverse syntax tree node associated with production
					// event-accessor-declarations: add-accessor-declaration remove-accessor-declaration

						m_add_accessor_declaration.Visit (visitor, appData);
						m_remove_accessor_declaration.Visit (visitor, appData);
				break;
				case event_accessor_declarations.production_kind.g_event_accessor_declarations_2:
					// traverse syntax tree node associated with production
					// event-accessor-declarations: remove-accessor-declaration add-accessor-declaration

						m_remove_accessor_declaration.Visit (visitor, appData);
						m_add_accessor_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_add_accessor_declaration?.reparent (this);
			m_remove_accessor_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule event-accessor-declarations
		//

		public void _init ()
		{
			m_add_accessor_declaration = null;
			m_remove_accessor_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule event-accessor-declarations

		// counter of all nodes associated with syntax rule event-accessor-declarations
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule event-accessor-declarations
		[DataMember (Name = "m_add_accessor_declaration")] public add_accessor_declaration m_add_accessor_declaration { get; private set; }
		[DataMember (Name = "m_remove_accessor_declaration")] public remove_accessor_declaration m_remove_accessor_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule event-accessor-declarations

		// delegate function (callback) prototype associated with syntax rule event-accessor-declarations
		public delegate bool event_accessor_declarations_Callback (SyntaxTreeCallbackReason reason, event_accessor_declarations.production_kind kind, event_accessor_declarations p_event_accessor_declarations);

		// event associated with syntax rule event-accessor-declarations
		public event event_accessor_declarations_Callback event_accessor_declarations_Event;

		// event trigger associated with syntax rule event-accessor-declarations
		public bool Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason reason, event_accessor_declarations.production_kind kind, event_accessor_declarations p_event_accessor_declarations)
		{
			bool? status = event_accessor_declarations_Event?.Invoke (reason, kind, p_event_accessor_declarations);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule event-accessor-declarations
		//
		// traverse syntax tree node associated with any production of syntax rule event-accessor-declarations
		//

		public void Traverse (event_accessor_declarations p_event_accessor_declarations)
		{
			if (p_event_accessor_declarations.isLocked())
				return;
			p_event_accessor_declarations.dolock();
			event_accessor_declarations.production_kind kind = (event_accessor_declarations.production_kind) p_event_accessor_declarations.kind;
			p_event_accessor_declarations.turn_reset ();
			if (Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_event_accessor_declarations))
			switch (kind)
			{
				case event_accessor_declarations.production_kind.g_event_accessor_declarations_1:
					// traverse syntax tree node associated with production
					// event-accessor-declarations: add-accessor-declaration remove-accessor-declaration

					if (Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_accessor_declarations))
						Traverse (p_event_accessor_declarations.m_add_accessor_declaration);
					p_event_accessor_declarations.turn_inc ();
					if (Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_accessor_declarations))
						Traverse (p_event_accessor_declarations.m_remove_accessor_declaration);
					p_event_accessor_declarations.turn_inc ();
					Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_accessor_declarations);
				break;
				case event_accessor_declarations.production_kind.g_event_accessor_declarations_2:
					// traverse syntax tree node associated with production
					// event-accessor-declarations: remove-accessor-declaration add-accessor-declaration

					if (Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_accessor_declarations))
						Traverse (p_event_accessor_declarations.m_remove_accessor_declaration);
					p_event_accessor_declarations.turn_inc ();
					if (Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_accessor_declarations))
						Traverse (p_event_accessor_declarations.m_add_accessor_declaration);
					p_event_accessor_declarations.turn_inc ();
					Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_accessor_declarations);
				break;
			}
			Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_event_accessor_declarations);
			p_event_accessor_declarations.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule event-accessor-declarations
		//

		public void TraverseCommon (event_accessor_declarations p_event_accessor_declarations)
		{
			event_accessor_declarations.production_kind kind = (event_accessor_declarations.production_kind) p_event_accessor_declarations.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_event_accessor_declarations))
			switch (kind)
			{
				case event_accessor_declarations.production_kind.g_event_accessor_declarations_1:
					// traverse syntax tree node associated with production
					// event-accessor-declarations: add-accessor-declaration remove-accessor-declaration

						TraverseCommon (p_event_accessor_declarations.m_add_accessor_declaration);
						TraverseCommon (p_event_accessor_declarations.m_remove_accessor_declaration);
				break;
				case event_accessor_declarations.production_kind.g_event_accessor_declarations_2:
					// traverse syntax tree node associated with production
					// event-accessor-declarations: remove-accessor-declaration add-accessor-declaration

						TraverseCommon (p_event_accessor_declarations.m_remove_accessor_declaration);
						TraverseCommon (p_event_accessor_declarations.m_add_accessor_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_event_accessor_declarations);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule event-accessor-declarations

		//
		// create syntax tree node associated with production
		// event-accessor-declarations: add-accessor-declaration remove-accessor-declaration

		//

		public event_accessor_declarations event_accessor_declarations_1 (add_accessor_declaration p_add_accessor_declaration, remove_accessor_declaration p_remove_accessor_declaration)
		{
			event_accessor_declarations p_event_accessor_declarations_ref = new event_accessor_declarations(p_add_accessor_declaration, p_remove_accessor_declaration);
			p_add_accessor_declaration.parent = p_event_accessor_declarations_ref;
			p_remove_accessor_declaration.parent = p_event_accessor_declarations_ref;
			Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_accessor_declarations.production_kind.g_event_accessor_declarations_1, p_event_accessor_declarations_ref);
			return p_event_accessor_declarations_ref;
		}

		//
		// create syntax tree node associated with production
		// event-accessor-declarations: remove-accessor-declaration add-accessor-declaration

		//

		public event_accessor_declarations event_accessor_declarations_2 (remove_accessor_declaration p_remove_accessor_declaration, add_accessor_declaration p_add_accessor_declaration)
		{
			event_accessor_declarations p_event_accessor_declarations_ref = new event_accessor_declarations(p_remove_accessor_declaration, p_add_accessor_declaration);
			p_remove_accessor_declaration.parent = p_event_accessor_declarations_ref;
			p_add_accessor_declaration.parent = p_event_accessor_declarations_ref;
			Raise_event_accessor_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_accessor_declarations.production_kind.g_event_accessor_declarations_2, p_event_accessor_declarations_ref);
			return p_event_accessor_declarations_ref;
		}
		#endregion
	};
}
