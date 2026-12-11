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
	// class associated with syntax rule variable-initializer-list-optional
	//

	[DataContract]
	public class	variable_initializer_list_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variable-initializer-list-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variable-initializer-list-optional
		{
			g_variable_initializer_list_optional_1 = 1,	// %empty

			g_variable_initializer_list_optional_2 = 2,	// variable-initializer-list

		};
		#endregion
		#region production markers associated with the syntax rule variable-initializer-list-optional

		// markers associated with production: variable-initializer-list-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: variable-initializer-list-optional -> variable-initializer-list

		public enum production_marker_2 : ushort
		{
			m_variable_initializer_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variable-initializer-list-optional

		// Constructor declaration(s) associated with production(s) of syntax rule variable-initializer-list-optional

		//
		// Constructor associated with the following production(s)
		// variable-initializer-list-optional -> %empty

		//

		public variable_initializer_list_optional () : base ((uint) ProductionID._variable_initializer_list_optional_ID, (uint) production_kind.g_variable_initializer_list_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// variable-initializer-list-optional -> variable-initializer-list

		//

		public variable_initializer_list_optional (variable_initializer_list p_variable_initializer_list) : base ((uint) ProductionID._variable_initializer_list_optional_ID, (uint) production_kind.g_variable_initializer_list_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_variable_initializer_list = p_variable_initializer_list;
		}

		// Copy constructor

		public variable_initializer_list_optional (variable_initializer_list_optional p_variable_initializer_list_optional) : base (p_variable_initializer_list_optional.id, p_variable_initializer_list_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variable_initializer_list_optional.appInfo;
			switch ((production_kind) p_variable_initializer_list_optional.kind)
			{
				case production_kind.g_variable_initializer_list_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_variable_initializer_list_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_variable_initializer_list = (p_variable_initializer_list_optional.m_variable_initializer_list != null) ? new variable_initializer_list (p_variable_initializer_list_optional.m_variable_initializer_list) : null) != null) m_variable_initializer_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variable_initializer_list_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variable_initializer_list_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_variable_initializer_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variable-initializer-list-optional

		// Content changing function(s) associated with production(s) of syntax rule variable-initializer-list-optional

		//
		// Content changing function associated with following production(s)
		// variable-initializer-list-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_initializer_list_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variable-initializer-list-optional -> variable-initializer-list

		//

		public void change(variable_initializer_list p_variable_initializer_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_initializer_list_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_variable_initializer_list = p_variable_initializer_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variable-initializer-list-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_variable_initializer_list != null) && m_variable_initializer_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variable-initializer-list-optional

		//
		// emit production tree node associated with any production of syntax rule variable-initializer-list-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variable_initializer_list_optional_1:
					// emit syntax tree node associated with production
					// variable-initializer-list-optional: %empty

				break;
				case production_kind.g_variable_initializer_list_optional_2:
					// emit syntax tree node associated with production
					// variable-initializer-list-optional: variable-initializer-list

					s += m_variable_initializer_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variable-initializer-list-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variable_initializer_list_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variable_initializer_list_optional_1:
					// emit syntax tree node associated with production
					// variable-initializer-list-optional: %empty

				break;
				case production_kind.g_variable_initializer_list_optional_2:
					// emit syntax tree node associated with production
					// variable-initializer-list-optional: variable-initializer-list

					s += m_variable_initializer_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variable-initializer-list-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer-list-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variable_initializer_list_optional.production_kind kind = (variable_initializer_list_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_1:
					// traverse syntax tree node associated with production
					// variable-initializer-list-optional: %empty

				break;
				case variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_2:
					// traverse syntax tree node associated with production
					// variable-initializer-list-optional: variable-initializer-list

						m_variable_initializer_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_variable_initializer_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variable-initializer-list-optional
		//

		public void _init ()
		{
			m_variable_initializer_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variable-initializer-list-optional

		// counter of all nodes associated with syntax rule variable-initializer-list-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variable-initializer-list-optional
		[DataMember (Name = "m_variable_initializer_list")] public variable_initializer_list m_variable_initializer_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variable-initializer-list-optional

		// delegate function (callback) prototype associated with syntax rule variable-initializer-list-optional
		public delegate bool variable_initializer_list_optional_Callback (SyntaxTreeCallbackReason reason, variable_initializer_list_optional.production_kind kind, variable_initializer_list_optional p_variable_initializer_list_optional);

		// event associated with syntax rule variable-initializer-list-optional
		public event variable_initializer_list_optional_Callback variable_initializer_list_optional_Event;

		// event trigger associated with syntax rule variable-initializer-list-optional
		public bool Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason reason, variable_initializer_list_optional.production_kind kind, variable_initializer_list_optional p_variable_initializer_list_optional)
		{
			bool? status = variable_initializer_list_optional_Event?.Invoke (reason, kind, p_variable_initializer_list_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variable-initializer-list-optional
		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer-list-optional
		//

		public void Traverse (variable_initializer_list_optional p_variable_initializer_list_optional)
		{
			if (p_variable_initializer_list_optional.isLocked())
				return;
			p_variable_initializer_list_optional.dolock();
			variable_initializer_list_optional.production_kind kind = (variable_initializer_list_optional.production_kind) p_variable_initializer_list_optional.kind;
			p_variable_initializer_list_optional.turn_reset ();
			if (Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variable_initializer_list_optional))
			switch (kind)
			{
				case variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_1:
					// traverse syntax tree node associated with production
					// variable-initializer-list-optional: %empty

				break;
				case variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_2:
					// traverse syntax tree node associated with production
					// variable-initializer-list-optional: variable-initializer-list

					if (Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_initializer_list_optional))
						Traverse (p_variable_initializer_list_optional.m_variable_initializer_list);
					p_variable_initializer_list_optional.turn_inc ();
					Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_initializer_list_optional);
				break;
			}
			Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variable_initializer_list_optional);
			p_variable_initializer_list_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer-list-optional
		//

		public void TraverseCommon (variable_initializer_list_optional p_variable_initializer_list_optional)
		{
			variable_initializer_list_optional.production_kind kind = (variable_initializer_list_optional.production_kind) p_variable_initializer_list_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variable_initializer_list_optional))
			switch (kind)
			{
				case variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_1:
					// traverse syntax tree node associated with production
					// variable-initializer-list-optional: %empty

				break;
				case variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_2:
					// traverse syntax tree node associated with production
					// variable-initializer-list-optional: variable-initializer-list

						TraverseCommon (p_variable_initializer_list_optional.m_variable_initializer_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variable_initializer_list_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variable-initializer-list-optional

		//
		// create syntax tree node associated with production
		// variable-initializer-list-optional: %empty

		//

		public variable_initializer_list_optional variable_initializer_list_optional_1 ()
		{
			variable_initializer_list_optional p_variable_initializer_list_optional_ref = new variable_initializer_list_optional();
			Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_1, p_variable_initializer_list_optional_ref);
			return p_variable_initializer_list_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// variable-initializer-list-optional: variable-initializer-list

		//

		public variable_initializer_list_optional variable_initializer_list_optional_2 (variable_initializer_list p_variable_initializer_list)
		{
			variable_initializer_list_optional p_variable_initializer_list_optional_ref = new variable_initializer_list_optional(p_variable_initializer_list);
			p_variable_initializer_list.parent = p_variable_initializer_list_optional_ref;
			Raise_variable_initializer_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_initializer_list_optional.production_kind.g_variable_initializer_list_optional_2, p_variable_initializer_list_optional_ref);
			return p_variable_initializer_list_optional_ref;
		}
		#endregion
	};
}
