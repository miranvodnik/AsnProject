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
	// class associated with syntax rule set-accessor-declaration-optional
	//

	[DataContract]
	public class	set_accessor_declaration_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule set-accessor-declaration-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule set-accessor-declaration-optional
		{
			g_set_accessor_declaration_optional_1 = 1,	// %empty

			g_set_accessor_declaration_optional_2 = 2,	// set-accessor-declaration

		};
		#endregion
		#region production markers associated with the syntax rule set-accessor-declaration-optional

		// markers associated with production: set-accessor-declaration-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: set-accessor-declaration-optional -> set-accessor-declaration

		public enum production_marker_2 : ushort
		{
			m_set_accessor_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule set-accessor-declaration-optional

		// Constructor declaration(s) associated with production(s) of syntax rule set-accessor-declaration-optional

		//
		// Constructor associated with the following production(s)
		// set-accessor-declaration-optional -> %empty

		//

		public set_accessor_declaration_optional () : base ((uint) ProductionID._set_accessor_declaration_optional_ID, (uint) production_kind.g_set_accessor_declaration_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// set-accessor-declaration-optional -> set-accessor-declaration

		//

		public set_accessor_declaration_optional (set_accessor_declaration p_set_accessor_declaration) : base ((uint) ProductionID._set_accessor_declaration_optional_ID, (uint) production_kind.g_set_accessor_declaration_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_set_accessor_declaration = p_set_accessor_declaration;
		}

		// Copy constructor

		public set_accessor_declaration_optional (set_accessor_declaration_optional p_set_accessor_declaration_optional) : base (p_set_accessor_declaration_optional.id, p_set_accessor_declaration_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_set_accessor_declaration_optional.appInfo;
			switch ((production_kind) p_set_accessor_declaration_optional.kind)
			{
				case production_kind.g_set_accessor_declaration_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_set_accessor_declaration_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_set_accessor_declaration = (p_set_accessor_declaration_optional.m_set_accessor_declaration != null) ? new set_accessor_declaration (p_set_accessor_declaration_optional.m_set_accessor_declaration) : null) != null) m_set_accessor_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "set_accessor_declaration_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new set_accessor_declaration_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_set_accessor_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule set-accessor-declaration-optional

		// Content changing function(s) associated with production(s) of syntax rule set-accessor-declaration-optional

		//
		// Content changing function associated with following production(s)
		// set-accessor-declaration-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_set_accessor_declaration_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// set-accessor-declaration-optional -> set-accessor-declaration

		//

		public void change(set_accessor_declaration p_set_accessor_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_set_accessor_declaration_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_set_accessor_declaration = p_set_accessor_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule set-accessor-declaration-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_set_accessor_declaration != null) && m_set_accessor_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule set-accessor-declaration-optional

		//
		// emit production tree node associated with any production of syntax rule set-accessor-declaration-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_set_accessor_declaration_optional_1:
					// emit syntax tree node associated with production
					// set-accessor-declaration-optional: %empty

				break;
				case production_kind.g_set_accessor_declaration_optional_2:
					// emit syntax tree node associated with production
					// set-accessor-declaration-optional: set-accessor-declaration

					s += m_set_accessor_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule set-accessor-declaration-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "set_accessor_declaration_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_set_accessor_declaration_optional_1:
					// emit syntax tree node associated with production
					// set-accessor-declaration-optional: %empty

				break;
				case production_kind.g_set_accessor_declaration_optional_2:
					// emit syntax tree node associated with production
					// set-accessor-declaration-optional: set-accessor-declaration

					s += m_set_accessor_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule set-accessor-declaration-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule set-accessor-declaration-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			set_accessor_declaration_optional.production_kind kind = (set_accessor_declaration_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_1:
					// traverse syntax tree node associated with production
					// set-accessor-declaration-optional: %empty

				break;
				case set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_2:
					// traverse syntax tree node associated with production
					// set-accessor-declaration-optional: set-accessor-declaration

						m_set_accessor_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_set_accessor_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule set-accessor-declaration-optional
		//

		public void _init ()
		{
			m_set_accessor_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule set-accessor-declaration-optional

		// counter of all nodes associated with syntax rule set-accessor-declaration-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule set-accessor-declaration-optional
		[DataMember (Name = "m_set_accessor_declaration")] public set_accessor_declaration m_set_accessor_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule set-accessor-declaration-optional

		// delegate function (callback) prototype associated with syntax rule set-accessor-declaration-optional
		public delegate bool set_accessor_declaration_optional_Callback (SyntaxTreeCallbackReason reason, set_accessor_declaration_optional.production_kind kind, set_accessor_declaration_optional p_set_accessor_declaration_optional);

		// event associated with syntax rule set-accessor-declaration-optional
		public event set_accessor_declaration_optional_Callback set_accessor_declaration_optional_Event;

		// event trigger associated with syntax rule set-accessor-declaration-optional
		public bool Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason reason, set_accessor_declaration_optional.production_kind kind, set_accessor_declaration_optional p_set_accessor_declaration_optional)
		{
			bool? status = set_accessor_declaration_optional_Event?.Invoke (reason, kind, p_set_accessor_declaration_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule set-accessor-declaration-optional
		//
		// traverse syntax tree node associated with any production of syntax rule set-accessor-declaration-optional
		//

		public void Traverse (set_accessor_declaration_optional p_set_accessor_declaration_optional)
		{
			if (p_set_accessor_declaration_optional.isLocked())
				return;
			p_set_accessor_declaration_optional.dolock();
			set_accessor_declaration_optional.production_kind kind = (set_accessor_declaration_optional.production_kind) p_set_accessor_declaration_optional.kind;
			p_set_accessor_declaration_optional.turn_reset ();
			if (Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_set_accessor_declaration_optional))
			switch (kind)
			{
				case set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_1:
					// traverse syntax tree node associated with production
					// set-accessor-declaration-optional: %empty

				break;
				case set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_2:
					// traverse syntax tree node associated with production
					// set-accessor-declaration-optional: set-accessor-declaration

					if (Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_set_accessor_declaration_optional))
						Traverse (p_set_accessor_declaration_optional.m_set_accessor_declaration);
					p_set_accessor_declaration_optional.turn_inc ();
					Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_set_accessor_declaration_optional);
				break;
			}
			Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_set_accessor_declaration_optional);
			p_set_accessor_declaration_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule set-accessor-declaration-optional
		//

		public void TraverseCommon (set_accessor_declaration_optional p_set_accessor_declaration_optional)
		{
			set_accessor_declaration_optional.production_kind kind = (set_accessor_declaration_optional.production_kind) p_set_accessor_declaration_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_set_accessor_declaration_optional))
			switch (kind)
			{
				case set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_1:
					// traverse syntax tree node associated with production
					// set-accessor-declaration-optional: %empty

				break;
				case set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_2:
					// traverse syntax tree node associated with production
					// set-accessor-declaration-optional: set-accessor-declaration

						TraverseCommon (p_set_accessor_declaration_optional.m_set_accessor_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_set_accessor_declaration_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule set-accessor-declaration-optional

		//
		// create syntax tree node associated with production
		// set-accessor-declaration-optional: %empty

		//

		public set_accessor_declaration_optional set_accessor_declaration_optional_1 ()
		{
			set_accessor_declaration_optional p_set_accessor_declaration_optional_ref = new set_accessor_declaration_optional();
			Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_1, p_set_accessor_declaration_optional_ref);
			return p_set_accessor_declaration_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// set-accessor-declaration-optional: set-accessor-declaration

		//

		public set_accessor_declaration_optional set_accessor_declaration_optional_2 (set_accessor_declaration p_set_accessor_declaration)
		{
			set_accessor_declaration_optional p_set_accessor_declaration_optional_ref = new set_accessor_declaration_optional(p_set_accessor_declaration);
			p_set_accessor_declaration.parent = p_set_accessor_declaration_optional_ref;
			Raise_set_accessor_declaration_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, set_accessor_declaration_optional.production_kind.g_set_accessor_declaration_optional_2, p_set_accessor_declaration_optional_ref);
			return p_set_accessor_declaration_optional_ref;
		}
		#endregion
	};
}
