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
	// class associated with syntax rule switch-labels
	//

	[DataContract]
	public class	switch_labels : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-labels
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-labels
		{
			g_switch_labels_1 = 1,	// switch-label

			g_switch_labels_2 = 2,	// switch-labels switch-label

		};
		#endregion
		#region production markers associated with the syntax rule switch-labels

		// markers associated with production: switch-labels -> switch-label

		public enum production_marker_1 : ushort
		{
			m_switch_label,
			final
		};

		// markers associated with production: switch-labels -> switch-labels switch-label

		public enum production_marker_2 : ushort
		{
			m_switch_labels,
			m_switch_label,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-labels

		// Constructor declaration(s) associated with production(s) of syntax rule switch-labels

		//
		// Constructor associated with the following production(s)
		// switch-labels -> switch-label

		//

		public switch_labels (switch_label p_switch_label) : base ((uint) ProductionID._switch_labels_ID, (uint) production_kind.g_switch_labels_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_switch_label = p_switch_label;
		}

		//
		// Constructor associated with the following production(s)
		// switch-labels -> switch-labels switch-label

		//

		public switch_labels (switch_labels p_switch_labels, switch_label p_switch_label) : base ((uint) ProductionID._switch_labels_ID, (uint) production_kind.g_switch_labels_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_switch_labels = p_switch_labels;
			children[1] = m_switch_label = p_switch_label;
		}

		public switch_labels () { }

		// Copy constructor

		public switch_labels (switch_labels p_switch_labels) : base (p_switch_labels.id, p_switch_labels.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_labels.appInfo;
			switch ((production_kind) p_switch_labels.kind)
			{
				case production_kind.g_switch_labels_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_switch_label = (p_switch_labels.m_switch_label != null) ? new switch_label (p_switch_labels.m_switch_label) : null) != null) m_switch_label.parent = this;
					break;
				case production_kind.g_switch_labels_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_switch_labels = (p_switch_labels.m_switch_labels != null) ? new switch_labels (p_switch_labels.m_switch_labels) : null) != null) m_switch_labels.parent = this;
					if ((children [1] = m_switch_label = (p_switch_labels.m_switch_label != null) ? new switch_label (p_switch_labels.m_switch_label) : null) != null) m_switch_label.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_labels" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_labels (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_switch_label?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-labels

		// Content changing function(s) associated with production(s) of syntax rule switch-labels

		//
		// Content changing function associated with following production(s)
		// switch-labels -> switch-label

		//

		public void change(switch_label p_switch_label)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_labels_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_switch_label = p_switch_label;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// switch-labels -> switch-labels switch-label

		//

		public void change(switch_labels p_switch_labels, switch_label p_switch_label)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_labels_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_switch_labels = p_switch_labels;
			children [1] = m_switch_label = p_switch_label;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-labels
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_switch_label != null) && node.m_switch_label.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-labels

		//
		// emit production tree node associated with any production of syntax rule switch-labels
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_switch_labels_1:
						// emit syntax tree node associated with production
						// switch-labels: switch-label

						s += " " + node.m_switch_label.Emit (depth - 1);
						break;
					case production_kind.g_switch_labels_2:
						// emit syntax tree node associated with production
						// switch-labels: switch-labels switch-label

						s += " " + node.m_switch_label.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-labels
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "switch_labels (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_switch_labels_1:
						// emit syntax tree node associated with production
						// switch-labels: switch-label

						str += node.m_switch_label.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_switch_labels_2:
						// emit syntax tree node associated with production
						// switch-labels: switch-labels switch-label

						str += ' ';
						str += node.m_switch_label.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-labels

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-labels with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					switch_labels.production_kind kind = (switch_labels.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case switch_labels.production_kind.g_switch_labels_1:
							// traverse syntax tree node associated with production
							// switch-labels: switch-label

							node.m_switch_label.Visit (visitor, appData);
							break;
						case switch_labels.production_kind.g_switch_labels_2:
							// traverse syntax tree node associated with production
							// switch-labels: switch-labels switch-label

							node.m_switch_label.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (switch_labels node = this; node != null; node = node.m_switch_labels)
			{
				node.parent = parent;
				node.m_switch_label?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule switch-labels
		//

		public void _init ()
		{
			m_switch_label = null;
			m_switch_labels = null;
		}

		public delegate object IteratorDelegate (switch_labels p_switch_labels, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<switch_labels> stack = new Stack<switch_labels> ();
			switch_labels p_switch_labels;
			for (p_switch_labels = this; p_switch_labels != null; p_switch_labels = p_switch_labels.m_switch_labels)
				stack.Push (p_switch_labels);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-labels

		// counter of all nodes associated with syntax rule switch-labels
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-labels
		[DataMember (Name = "m_switch_label")] public switch_label m_switch_label { get; private set; }
		[DataMember (Name = "m_switch_labels")] public switch_labels m_switch_labels { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-labels

		// delegate function (callback) prototype associated with syntax rule switch-labels
		public delegate bool switch_labels_Callback (SyntaxTreeCallbackReason reason, switch_labels.production_kind kind, switch_labels p_switch_labels);

		// event associated with syntax rule switch-labels
		public event switch_labels_Callback switch_labels_Event;

		// event trigger associated with syntax rule switch-labels
		public bool Raise_switch_labels_Event (SyntaxTreeCallbackReason reason, switch_labels.production_kind kind, switch_labels p_switch_labels)
		{
			bool? status = switch_labels_Event?.Invoke (reason, kind, p_switch_labels);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-labels
		//
		// traverse syntax tree node associated with any production of syntax rule switch-labels
		//

		public void Traverse (switch_labels p_switch_labels)
		{
			if (p_switch_labels.isLocked())
				return;
			if (Raise_switch_labels_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (switch_labels.production_kind) p_switch_labels.kind, p_switch_labels))
				p_switch_labels.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					switch_labels.production_kind kind = (switch_labels.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case switch_labels.production_kind.g_switch_labels_1:
								// traverse syntax tree node associated with production
								// switch-labels: switch-label

								if (Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_switch_label);
								node.turn_inc ();
								Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case switch_labels.production_kind.g_switch_labels_2:
								// traverse syntax tree node associated with production
								// switch-labels: switch-labels switch-label

								if (Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_switch_label);
								node.turn_inc ();
								Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_switch_labels_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_switch_labels_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (switch_labels.production_kind) p_switch_labels.kind, p_switch_labels);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-labels
		//

		public void TraverseCommon (switch_labels p_switch_labels)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_switch_labels.kind, p_switch_labels))
				p_switch_labels.Iterate (null, (node, appData) =>
				{
					switch_labels.production_kind kind = (switch_labels.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case switch_labels.production_kind.g_switch_labels_1:
							// traverse syntax tree node associated with production
							// switch-labels: switch-label

							TraverseCommon (node.m_switch_label);
							break;
						case switch_labels.production_kind.g_switch_labels_2:
							// traverse syntax tree node associated with production
							// switch-labels: switch-labels switch-label

							TraverseCommon (node.m_switch_label);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_switch_labels.kind, p_switch_labels);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-labels

		//
		// create syntax tree node associated with production
		// switch-labels: switch-label

		//

		public switch_labels switch_labels_1 (switch_label p_switch_label)
		{
			switch_labels p_switch_labels_ref = new switch_labels(p_switch_label);
			p_switch_label.parent = p_switch_labels_ref;
			Raise_switch_labels_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_labels.production_kind.g_switch_labels_1, p_switch_labels_ref);
			return p_switch_labels_ref;
		}

		//
		// create syntax tree node associated with production
		// switch-labels: switch-labels switch-label

		//

		public switch_labels switch_labels_2 (switch_labels p_switch_labels, switch_label p_switch_label)
		{
			switch_labels p_switch_labels_ref = new switch_labels(p_switch_labels, p_switch_label);
			p_switch_labels.parent = p_switch_labels_ref;
			p_switch_label.parent = p_switch_labels_ref;
			Raise_switch_labels_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_labels.production_kind.g_switch_labels_2, p_switch_labels_ref);
			return p_switch_labels_ref;
		}
		#endregion
	};
}
