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
	// class associated with syntax rule argument-name-optional
	//

	[DataContract]
	public class	argument_name_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule argument-name-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule argument-name-optional
		{
			g_argument_name_optional_1 = 1,	// %empty

			g_argument_name_optional_2 = 2,	// argument-name

		};
		#endregion
		#region production markers associated with the syntax rule argument-name-optional

		// markers associated with production: argument-name-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: argument-name-optional -> argument-name

		public enum production_marker_2 : ushort
		{
			m_argument_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule argument-name-optional

		// Constructor declaration(s) associated with production(s) of syntax rule argument-name-optional

		//
		// Constructor associated with the following production(s)
		// argument-name-optional -> %empty

		//

		public argument_name_optional () : base ((uint) ProductionID._argument_name_optional_ID, (uint) production_kind.g_argument_name_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// argument-name-optional -> argument-name

		//

		public argument_name_optional (argument_name p_argument_name) : base ((uint) ProductionID._argument_name_optional_ID, (uint) production_kind.g_argument_name_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_argument_name = p_argument_name;
		}

		// Copy constructor

		public argument_name_optional (argument_name_optional p_argument_name_optional) : base (p_argument_name_optional.id, p_argument_name_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_argument_name_optional.appInfo;
			switch ((production_kind) p_argument_name_optional.kind)
			{
				case production_kind.g_argument_name_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_argument_name_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_argument_name = (p_argument_name_optional.m_argument_name != null) ? new argument_name (p_argument_name_optional.m_argument_name) : null) != null) m_argument_name.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "argument_name_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new argument_name_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_argument_name?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule argument-name-optional

		// Content changing function(s) associated with production(s) of syntax rule argument-name-optional

		//
		// Content changing function associated with following production(s)
		// argument-name-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_name_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// argument-name-optional -> argument-name

		//

		public void change(argument_name p_argument_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_name_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_argument_name = p_argument_name;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule argument-name-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_argument_name != null) && m_argument_name.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule argument-name-optional

		//
		// emit production tree node associated with any production of syntax rule argument-name-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_argument_name_optional_1:
					// emit syntax tree node associated with production
					// argument-name-optional: %empty

				break;
				case production_kind.g_argument_name_optional_2:
					// emit syntax tree node associated with production
					// argument-name-optional: argument-name

					s += m_argument_name.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule argument-name-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "argument_name_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_argument_name_optional_1:
					// emit syntax tree node associated with production
					// argument-name-optional: %empty

				break;
				case production_kind.g_argument_name_optional_2:
					// emit syntax tree node associated with production
					// argument-name-optional: argument-name

					s += m_argument_name.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule argument-name-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule argument-name-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			argument_name_optional.production_kind kind = (argument_name_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case argument_name_optional.production_kind.g_argument_name_optional_1:
					// traverse syntax tree node associated with production
					// argument-name-optional: %empty

				break;
				case argument_name_optional.production_kind.g_argument_name_optional_2:
					// traverse syntax tree node associated with production
					// argument-name-optional: argument-name

						m_argument_name.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_argument_name?.reparent (this);
		}

		//
		// initialize object associated with syntax rule argument-name-optional
		//

		public void _init ()
		{
			m_argument_name = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule argument-name-optional

		// counter of all nodes associated with syntax rule argument-name-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule argument-name-optional
		[DataMember (Name = "m_argument_name")] public argument_name m_argument_name { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule argument-name-optional

		// delegate function (callback) prototype associated with syntax rule argument-name-optional
		public delegate bool argument_name_optional_Callback (SyntaxTreeCallbackReason reason, argument_name_optional.production_kind kind, argument_name_optional p_argument_name_optional);

		// event associated with syntax rule argument-name-optional
		public event argument_name_optional_Callback argument_name_optional_Event;

		// event trigger associated with syntax rule argument-name-optional
		public bool Raise_argument_name_optional_Event (SyntaxTreeCallbackReason reason, argument_name_optional.production_kind kind, argument_name_optional p_argument_name_optional)
		{
			bool? status = argument_name_optional_Event?.Invoke (reason, kind, p_argument_name_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule argument-name-optional
		//
		// traverse syntax tree node associated with any production of syntax rule argument-name-optional
		//

		public void Traverse (argument_name_optional p_argument_name_optional)
		{
			if (p_argument_name_optional.isLocked())
				return;
			p_argument_name_optional.dolock();
			argument_name_optional.production_kind kind = (argument_name_optional.production_kind) p_argument_name_optional.kind;
			p_argument_name_optional.turn_reset ();
			if (Raise_argument_name_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_argument_name_optional))
			switch (kind)
			{
				case argument_name_optional.production_kind.g_argument_name_optional_1:
					// traverse syntax tree node associated with production
					// argument-name-optional: %empty

				break;
				case argument_name_optional.production_kind.g_argument_name_optional_2:
					// traverse syntax tree node associated with production
					// argument-name-optional: argument-name

					if (Raise_argument_name_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_name_optional))
						Traverse (p_argument_name_optional.m_argument_name);
					p_argument_name_optional.turn_inc ();
					Raise_argument_name_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_name_optional);
				break;
			}
			Raise_argument_name_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_argument_name_optional);
			p_argument_name_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule argument-name-optional
		//

		public void TraverseCommon (argument_name_optional p_argument_name_optional)
		{
			argument_name_optional.production_kind kind = (argument_name_optional.production_kind) p_argument_name_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_argument_name_optional))
			switch (kind)
			{
				case argument_name_optional.production_kind.g_argument_name_optional_1:
					// traverse syntax tree node associated with production
					// argument-name-optional: %empty

				break;
				case argument_name_optional.production_kind.g_argument_name_optional_2:
					// traverse syntax tree node associated with production
					// argument-name-optional: argument-name

						TraverseCommon (p_argument_name_optional.m_argument_name);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_argument_name_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule argument-name-optional

		//
		// create syntax tree node associated with production
		// argument-name-optional: %empty

		//

		public argument_name_optional argument_name_optional_1 ()
		{
			argument_name_optional p_argument_name_optional_ref = new argument_name_optional();
			Raise_argument_name_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_name_optional.production_kind.g_argument_name_optional_1, p_argument_name_optional_ref);
			return p_argument_name_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// argument-name-optional: argument-name

		//

		public argument_name_optional argument_name_optional_2 (argument_name p_argument_name)
		{
			argument_name_optional p_argument_name_optional_ref = new argument_name_optional(p_argument_name);
			p_argument_name.parent = p_argument_name_optional_ref;
			Raise_argument_name_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_name_optional.production_kind.g_argument_name_optional_2, p_argument_name_optional_ref);
			return p_argument_name_optional_ref;
		}
		#endregion
	};
}
