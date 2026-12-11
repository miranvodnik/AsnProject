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
	// class associated with syntax rule positional-argument-list-optional
	//

	[DataContract]
	public class	positional_argument_list_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule positional-argument-list-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule positional-argument-list-optional
		{
			g_positional_argument_list_optional_1 = 1,	// %empty

			g_positional_argument_list_optional_2 = 2,	// positional-argument-list

		};
		#endregion
		#region production markers associated with the syntax rule positional-argument-list-optional

		// markers associated with production: positional-argument-list-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: positional-argument-list-optional -> positional-argument-list

		public enum production_marker_2 : ushort
		{
			m_positional_argument_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule positional-argument-list-optional

		// Constructor declaration(s) associated with production(s) of syntax rule positional-argument-list-optional

		//
		// Constructor associated with the following production(s)
		// positional-argument-list-optional -> %empty

		//

		public positional_argument_list_optional () : base ((uint) ProductionID._positional_argument_list_optional_ID, (uint) production_kind.g_positional_argument_list_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// positional-argument-list-optional -> positional-argument-list

		//

		public positional_argument_list_optional (positional_argument_list p_positional_argument_list) : base ((uint) ProductionID._positional_argument_list_optional_ID, (uint) production_kind.g_positional_argument_list_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_positional_argument_list = p_positional_argument_list;
		}

		// Copy constructor

		public positional_argument_list_optional (positional_argument_list_optional p_positional_argument_list_optional) : base (p_positional_argument_list_optional.id, p_positional_argument_list_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_positional_argument_list_optional.appInfo;
			switch ((production_kind) p_positional_argument_list_optional.kind)
			{
				case production_kind.g_positional_argument_list_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_positional_argument_list_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_positional_argument_list = (p_positional_argument_list_optional.m_positional_argument_list != null) ? new positional_argument_list (p_positional_argument_list_optional.m_positional_argument_list) : null) != null) m_positional_argument_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "positional_argument_list_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new positional_argument_list_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_positional_argument_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule positional-argument-list-optional

		// Content changing function(s) associated with production(s) of syntax rule positional-argument-list-optional

		//
		// Content changing function associated with following production(s)
		// positional-argument-list-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_positional_argument_list_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// positional-argument-list-optional -> positional-argument-list

		//

		public void change(positional_argument_list p_positional_argument_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_positional_argument_list_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_positional_argument_list = p_positional_argument_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule positional-argument-list-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_positional_argument_list != null) && m_positional_argument_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule positional-argument-list-optional

		//
		// emit production tree node associated with any production of syntax rule positional-argument-list-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_positional_argument_list_optional_1:
					// emit syntax tree node associated with production
					// positional-argument-list-optional: %empty

				break;
				case production_kind.g_positional_argument_list_optional_2:
					// emit syntax tree node associated with production
					// positional-argument-list-optional: positional-argument-list

					s += m_positional_argument_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule positional-argument-list-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "positional_argument_list_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_positional_argument_list_optional_1:
					// emit syntax tree node associated with production
					// positional-argument-list-optional: %empty

				break;
				case production_kind.g_positional_argument_list_optional_2:
					// emit syntax tree node associated with production
					// positional-argument-list-optional: positional-argument-list

					s += m_positional_argument_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule positional-argument-list-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument-list-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			positional_argument_list_optional.production_kind kind = (positional_argument_list_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case positional_argument_list_optional.production_kind.g_positional_argument_list_optional_1:
					// traverse syntax tree node associated with production
					// positional-argument-list-optional: %empty

				break;
				case positional_argument_list_optional.production_kind.g_positional_argument_list_optional_2:
					// traverse syntax tree node associated with production
					// positional-argument-list-optional: positional-argument-list

						m_positional_argument_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_positional_argument_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule positional-argument-list-optional
		//

		public void _init ()
		{
			m_positional_argument_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule positional-argument-list-optional

		// counter of all nodes associated with syntax rule positional-argument-list-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule positional-argument-list-optional
		[DataMember (Name = "m_positional_argument_list")] public positional_argument_list m_positional_argument_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule positional-argument-list-optional

		// delegate function (callback) prototype associated with syntax rule positional-argument-list-optional
		public delegate bool positional_argument_list_optional_Callback (SyntaxTreeCallbackReason reason, positional_argument_list_optional.production_kind kind, positional_argument_list_optional p_positional_argument_list_optional);

		// event associated with syntax rule positional-argument-list-optional
		public event positional_argument_list_optional_Callback positional_argument_list_optional_Event;

		// event trigger associated with syntax rule positional-argument-list-optional
		public bool Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason reason, positional_argument_list_optional.production_kind kind, positional_argument_list_optional p_positional_argument_list_optional)
		{
			bool? status = positional_argument_list_optional_Event?.Invoke (reason, kind, p_positional_argument_list_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule positional-argument-list-optional
		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument-list-optional
		//

		public void Traverse (positional_argument_list_optional p_positional_argument_list_optional)
		{
			if (p_positional_argument_list_optional.isLocked())
				return;
			p_positional_argument_list_optional.dolock();
			positional_argument_list_optional.production_kind kind = (positional_argument_list_optional.production_kind) p_positional_argument_list_optional.kind;
			p_positional_argument_list_optional.turn_reset ();
			if (Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_positional_argument_list_optional))
			switch (kind)
			{
				case positional_argument_list_optional.production_kind.g_positional_argument_list_optional_1:
					// traverse syntax tree node associated with production
					// positional-argument-list-optional: %empty

				break;
				case positional_argument_list_optional.production_kind.g_positional_argument_list_optional_2:
					// traverse syntax tree node associated with production
					// positional-argument-list-optional: positional-argument-list

					if (Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_positional_argument_list_optional))
						Traverse (p_positional_argument_list_optional.m_positional_argument_list);
					p_positional_argument_list_optional.turn_inc ();
					Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_positional_argument_list_optional);
				break;
			}
			Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_positional_argument_list_optional);
			p_positional_argument_list_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule positional-argument-list-optional
		//

		public void TraverseCommon (positional_argument_list_optional p_positional_argument_list_optional)
		{
			positional_argument_list_optional.production_kind kind = (positional_argument_list_optional.production_kind) p_positional_argument_list_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_positional_argument_list_optional))
			switch (kind)
			{
				case positional_argument_list_optional.production_kind.g_positional_argument_list_optional_1:
					// traverse syntax tree node associated with production
					// positional-argument-list-optional: %empty

				break;
				case positional_argument_list_optional.production_kind.g_positional_argument_list_optional_2:
					// traverse syntax tree node associated with production
					// positional-argument-list-optional: positional-argument-list

						TraverseCommon (p_positional_argument_list_optional.m_positional_argument_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_positional_argument_list_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule positional-argument-list-optional

		//
		// create syntax tree node associated with production
		// positional-argument-list-optional: %empty

		//

		public positional_argument_list_optional positional_argument_list_optional_1 ()
		{
			positional_argument_list_optional p_positional_argument_list_optional_ref = new positional_argument_list_optional();
			Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, positional_argument_list_optional.production_kind.g_positional_argument_list_optional_1, p_positional_argument_list_optional_ref);
			return p_positional_argument_list_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// positional-argument-list-optional: positional-argument-list

		//

		public positional_argument_list_optional positional_argument_list_optional_2 (positional_argument_list p_positional_argument_list)
		{
			positional_argument_list_optional p_positional_argument_list_optional_ref = new positional_argument_list_optional(p_positional_argument_list);
			p_positional_argument_list.parent = p_positional_argument_list_optional_ref;
			Raise_positional_argument_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, positional_argument_list_optional.production_kind.g_positional_argument_list_optional_2, p_positional_argument_list_optional_ref);
			return p_positional_argument_list_optional_ref;
		}
		#endregion
	};
}
