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
	// class associated with syntax rule array-initializer-optional
	//

	[DataContract]
	public class	array_initializer_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule array-initializer-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule array-initializer-optional
		{
			g_array_initializer_optional_1 = 1,	// %empty

			g_array_initializer_optional_2 = 2,	// array-initializer

		};
		#endregion
		#region production markers associated with the syntax rule array-initializer-optional

		// markers associated with production: array-initializer-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: array-initializer-optional -> array-initializer

		public enum production_marker_2 : ushort
		{
			m_array_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule array-initializer-optional

		// Constructor declaration(s) associated with production(s) of syntax rule array-initializer-optional

		//
		// Constructor associated with the following production(s)
		// array-initializer-optional -> %empty

		//

		public array_initializer_optional () : base ((uint) ProductionID._array_initializer_optional_ID, (uint) production_kind.g_array_initializer_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// array-initializer-optional -> array-initializer

		//

		public array_initializer_optional (array_initializer p_array_initializer) : base ((uint) ProductionID._array_initializer_optional_ID, (uint) production_kind.g_array_initializer_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_array_initializer = p_array_initializer;
		}

		// Copy constructor

		public array_initializer_optional (array_initializer_optional p_array_initializer_optional) : base (p_array_initializer_optional.id, p_array_initializer_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_array_initializer_optional.appInfo;
			switch ((production_kind) p_array_initializer_optional.kind)
			{
				case production_kind.g_array_initializer_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_array_initializer_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_array_initializer = (p_array_initializer_optional.m_array_initializer != null) ? new array_initializer (p_array_initializer_optional.m_array_initializer) : null) != null) m_array_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "array_initializer_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new array_initializer_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_array_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule array-initializer-optional

		// Content changing function(s) associated with production(s) of syntax rule array-initializer-optional

		//
		// Content changing function associated with following production(s)
		// array-initializer-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_array_initializer_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// array-initializer-optional -> array-initializer

		//

		public void change(array_initializer p_array_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_array_initializer_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_array_initializer = p_array_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule array-initializer-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_array_initializer != null) && m_array_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule array-initializer-optional

		//
		// emit production tree node associated with any production of syntax rule array-initializer-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_array_initializer_optional_1:
					// emit syntax tree node associated with production
					// array-initializer-optional: %empty

				break;
				case production_kind.g_array_initializer_optional_2:
					// emit syntax tree node associated with production
					// array-initializer-optional: array-initializer

					s += m_array_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule array-initializer-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "array_initializer_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_array_initializer_optional_1:
					// emit syntax tree node associated with production
					// array-initializer-optional: %empty

				break;
				case production_kind.g_array_initializer_optional_2:
					// emit syntax tree node associated with production
					// array-initializer-optional: array-initializer

					s += m_array_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule array-initializer-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule array-initializer-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			array_initializer_optional.production_kind kind = (array_initializer_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case array_initializer_optional.production_kind.g_array_initializer_optional_1:
					// traverse syntax tree node associated with production
					// array-initializer-optional: %empty

				break;
				case array_initializer_optional.production_kind.g_array_initializer_optional_2:
					// traverse syntax tree node associated with production
					// array-initializer-optional: array-initializer

						m_array_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_array_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule array-initializer-optional
		//

		public void _init ()
		{
			m_array_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule array-initializer-optional

		// counter of all nodes associated with syntax rule array-initializer-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule array-initializer-optional
		[DataMember (Name = "m_array_initializer")] public array_initializer m_array_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule array-initializer-optional

		// delegate function (callback) prototype associated with syntax rule array-initializer-optional
		public delegate bool array_initializer_optional_Callback (SyntaxTreeCallbackReason reason, array_initializer_optional.production_kind kind, array_initializer_optional p_array_initializer_optional);

		// event associated with syntax rule array-initializer-optional
		public event array_initializer_optional_Callback array_initializer_optional_Event;

		// event trigger associated with syntax rule array-initializer-optional
		public bool Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason reason, array_initializer_optional.production_kind kind, array_initializer_optional p_array_initializer_optional)
		{
			bool? status = array_initializer_optional_Event?.Invoke (reason, kind, p_array_initializer_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule array-initializer-optional
		//
		// traverse syntax tree node associated with any production of syntax rule array-initializer-optional
		//

		public void Traverse (array_initializer_optional p_array_initializer_optional)
		{
			if (p_array_initializer_optional.isLocked())
				return;
			p_array_initializer_optional.dolock();
			array_initializer_optional.production_kind kind = (array_initializer_optional.production_kind) p_array_initializer_optional.kind;
			p_array_initializer_optional.turn_reset ();
			if (Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_array_initializer_optional))
			switch (kind)
			{
				case array_initializer_optional.production_kind.g_array_initializer_optional_1:
					// traverse syntax tree node associated with production
					// array-initializer-optional: %empty

				break;
				case array_initializer_optional.production_kind.g_array_initializer_optional_2:
					// traverse syntax tree node associated with production
					// array-initializer-optional: array-initializer

					if (Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_initializer_optional))
						Traverse (p_array_initializer_optional.m_array_initializer);
					p_array_initializer_optional.turn_inc ();
					Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_initializer_optional);
				break;
			}
			Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_array_initializer_optional);
			p_array_initializer_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule array-initializer-optional
		//

		public void TraverseCommon (array_initializer_optional p_array_initializer_optional)
		{
			array_initializer_optional.production_kind kind = (array_initializer_optional.production_kind) p_array_initializer_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_array_initializer_optional))
			switch (kind)
			{
				case array_initializer_optional.production_kind.g_array_initializer_optional_1:
					// traverse syntax tree node associated with production
					// array-initializer-optional: %empty

				break;
				case array_initializer_optional.production_kind.g_array_initializer_optional_2:
					// traverse syntax tree node associated with production
					// array-initializer-optional: array-initializer

						TraverseCommon (p_array_initializer_optional.m_array_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_array_initializer_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule array-initializer-optional

		//
		// create syntax tree node associated with production
		// array-initializer-optional: %empty

		//

		public array_initializer_optional array_initializer_optional_1 ()
		{
			array_initializer_optional p_array_initializer_optional_ref = new array_initializer_optional();
			Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_initializer_optional.production_kind.g_array_initializer_optional_1, p_array_initializer_optional_ref);
			return p_array_initializer_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// array-initializer-optional: array-initializer

		//

		public array_initializer_optional array_initializer_optional_2 (array_initializer p_array_initializer)
		{
			array_initializer_optional p_array_initializer_optional_ref = new array_initializer_optional(p_array_initializer);
			p_array_initializer.parent = p_array_initializer_optional_ref;
			Raise_array_initializer_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_initializer_optional.production_kind.g_array_initializer_optional_2, p_array_initializer_optional_ref);
			return p_array_initializer_optional_ref;
		}
		#endregion
	};
}
