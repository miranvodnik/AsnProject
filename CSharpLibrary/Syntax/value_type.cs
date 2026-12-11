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
	// class associated with syntax rule value-type
	//

	[DataContract]
	public class	value_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule value-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule value-type
		{
			g_value_type_1 = 1,	// non-nullable-value-type

			g_value_type_2 = 2,	// nullable-value-type

		};
		#endregion
		#region production markers associated with the syntax rule value-type

		// markers associated with production: value-type -> non-nullable-value-type

		public enum production_marker_1 : ushort
		{
			m_non_nullable_value_type,
			final
		};

		// markers associated with production: value-type -> nullable-value-type

		public enum production_marker_2 : ushort
		{
			m_nullable_value_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule value-type

		// Constructor declaration(s) associated with production(s) of syntax rule value-type

		//
		// Constructor associated with the following production(s)
		// value-type -> non-nullable-value-type

		//

		public value_type (non_nullable_value_type p_non_nullable_value_type) : base ((uint) ProductionID._value_type_ID, (uint) production_kind.g_value_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_non_nullable_value_type = p_non_nullable_value_type;
		}

		//
		// Constructor associated with the following production(s)
		// value-type -> nullable-value-type

		//

		public value_type (nullable_value_type p_nullable_value_type) : base ((uint) ProductionID._value_type_ID, (uint) production_kind.g_value_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_nullable_value_type = p_nullable_value_type;
		}

		public value_type () { }

		// Copy constructor

		public value_type (value_type p_value_type) : base (p_value_type.id, p_value_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_value_type.appInfo;
			switch ((production_kind) p_value_type.kind)
			{
				case production_kind.g_value_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_non_nullable_value_type = (p_value_type.m_non_nullable_value_type != null) ? new non_nullable_value_type (p_value_type.m_non_nullable_value_type) : null) != null) m_non_nullable_value_type.parent = this;
					break;
				case production_kind.g_value_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_nullable_value_type = (p_value_type.m_nullable_value_type != null) ? new nullable_value_type (p_value_type.m_nullable_value_type) : null) != null) m_nullable_value_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "value_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new value_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_non_nullable_value_type?.Dispose ();
			m_nullable_value_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule value-type

		// Content changing function(s) associated with production(s) of syntax rule value-type

		//
		// Content changing function associated with following production(s)
		// value-type -> non-nullable-value-type

		//

		public void change(non_nullable_value_type p_non_nullable_value_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_value_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_non_nullable_value_type = p_non_nullable_value_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// value-type -> nullable-value-type

		//

		public void change(nullable_value_type p_nullable_value_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_value_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_nullable_value_type = p_nullable_value_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule value-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_non_nullable_value_type != null) && m_non_nullable_value_type.checkInclusion (element) ||
				(m_nullable_value_type != null) && m_nullable_value_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule value-type

		//
		// emit production tree node associated with any production of syntax rule value-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_value_type_1:
					// emit syntax tree node associated with production
					// value-type: non-nullable-value-type

					s += m_non_nullable_value_type.Emit (depth - 1);
				break;
				case production_kind.g_value_type_2:
					// emit syntax tree node associated with production
					// value-type: nullable-value-type

					s += m_nullable_value_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule value-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "value_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_value_type_1:
					// emit syntax tree node associated with production
					// value-type: non-nullable-value-type

					s += m_non_nullable_value_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_value_type_2:
					// emit syntax tree node associated with production
					// value-type: nullable-value-type

					s += m_nullable_value_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule value-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule value-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			value_type.production_kind kind = (value_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case value_type.production_kind.g_value_type_1:
					// traverse syntax tree node associated with production
					// value-type: non-nullable-value-type

						m_non_nullable_value_type.Visit (visitor, appData);
				break;
				case value_type.production_kind.g_value_type_2:
					// traverse syntax tree node associated with production
					// value-type: nullable-value-type

						m_nullable_value_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_non_nullable_value_type?.reparent (this);
			m_nullable_value_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule value-type
		//

		public void _init ()
		{
			m_non_nullable_value_type = null;
			m_nullable_value_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule value-type

		// counter of all nodes associated with syntax rule value-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule value-type
		[DataMember (Name = "m_non_nullable_value_type")] public non_nullable_value_type m_non_nullable_value_type { get; private set; }
		[DataMember (Name = "m_nullable_value_type")] public nullable_value_type m_nullable_value_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule value-type

		// delegate function (callback) prototype associated with syntax rule value-type
		public delegate bool value_type_Callback (SyntaxTreeCallbackReason reason, value_type.production_kind kind, value_type p_value_type);

		// event associated with syntax rule value-type
		public event value_type_Callback value_type_Event;

		// event trigger associated with syntax rule value-type
		public bool Raise_value_type_Event (SyntaxTreeCallbackReason reason, value_type.production_kind kind, value_type p_value_type)
		{
			bool? status = value_type_Event?.Invoke (reason, kind, p_value_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule value-type
		//
		// traverse syntax tree node associated with any production of syntax rule value-type
		//

		public void Traverse (value_type p_value_type)
		{
			if (p_value_type.isLocked())
				return;
			p_value_type.dolock();
			value_type.production_kind kind = (value_type.production_kind) p_value_type.kind;
			p_value_type.turn_reset ();
			if (Raise_value_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_value_type))
			switch (kind)
			{
				case value_type.production_kind.g_value_type_1:
					// traverse syntax tree node associated with production
					// value-type: non-nullable-value-type

					if (Raise_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_value_type))
						Traverse (p_value_type.m_non_nullable_value_type);
					p_value_type.turn_inc ();
					Raise_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_value_type);
				break;
				case value_type.production_kind.g_value_type_2:
					// traverse syntax tree node associated with production
					// value-type: nullable-value-type

					if (Raise_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_value_type))
						Traverse (p_value_type.m_nullable_value_type);
					p_value_type.turn_inc ();
					Raise_value_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_value_type);
				break;
			}
			Raise_value_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_value_type);
			p_value_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule value-type
		//

		public void TraverseCommon (value_type p_value_type)
		{
			value_type.production_kind kind = (value_type.production_kind) p_value_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_value_type))
			switch (kind)
			{
				case value_type.production_kind.g_value_type_1:
					// traverse syntax tree node associated with production
					// value-type: non-nullable-value-type

						TraverseCommon (p_value_type.m_non_nullable_value_type);
				break;
				case value_type.production_kind.g_value_type_2:
					// traverse syntax tree node associated with production
					// value-type: nullable-value-type

						TraverseCommon (p_value_type.m_nullable_value_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_value_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule value-type

		//
		// create syntax tree node associated with production
		// value-type: non-nullable-value-type

		//

		public value_type value_type_1 (non_nullable_value_type p_non_nullable_value_type)
		{
			value_type p_value_type_ref = new value_type(p_non_nullable_value_type);
			p_non_nullable_value_type.parent = p_value_type_ref;
			Raise_value_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, value_type.production_kind.g_value_type_1, p_value_type_ref);
			return p_value_type_ref;
		}

		//
		// create syntax tree node associated with production
		// value-type: nullable-value-type

		//

		public value_type value_type_2 (nullable_value_type p_nullable_value_type)
		{
			value_type p_value_type_ref = new value_type(p_nullable_value_type);
			p_nullable_value_type.parent = p_value_type_ref;
			Raise_value_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, value_type.production_kind.g_value_type_2, p_value_type_ref);
			return p_value_type_ref;
		}
		#endregion
	};
}
